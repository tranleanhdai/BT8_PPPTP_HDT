using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BT8_2
{
    public partial class Form1 : Form
    {
        // DÙNG 1 TÊN DUY NHẤT: _connStr
        private readonly string _connStr =
            "Server=DESKTOP-NG5TJ8L\\MSSQLSERVER01;Database=QuanLyBanSach;" +
            "User Id=sa;Password=123;Encrypt=False;TrustServerCertificate=True;";

        private SqlConnection sqlCon; // có thể để null

        public Form1()
        {
            InitializeComponent();
        }

        // Mở kết nối
        private void MoKetNoi()
        {
            if (sqlCon == null)
                sqlCon = new SqlConnection(_connStr);  // dùng _connStr (không phải strCon)

            if (sqlCon.State == ConnectionState.Closed)
                sqlCon.Open();
        }

        // Đóng kết nối
        private void DongKetNoi()
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open)
                sqlCon.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HienThiDanhSachNXB();
            txtMaNXB.Focus();
        }

        // Hiển thị danh sách nhà xuất bản vào ListView
        private void HienThiDanhSachNXB()
        {
            MoKetNoi();

            // Dùng câu lệnh SELECT trực tiếp để chắc chắn chạy được
            using (var cmd = new SqlCommand(
                "SELECT NXB, TenNXB, DiaChi FROM dbo.NhaXuatBan ORDER BY NXB;", sqlCon))
            using (var reader = cmd.ExecuteReader())
            {
                lsvDanhSach.Items.Clear();
                while (reader.Read())
                {
                    string ma = reader.GetString(0).Trim();
                    string ten = reader.GetString(1);
                    string diaChi = reader.GetString(2);

                    var lvi = new ListViewItem(ma);
                    lvi.SubItems.Add(ten);
                    lvi.SubItems.Add(diaChi);
                    lsvDanhSach.Items.Add(lvi);
                }
            }
        }

        private void lsvDanhSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvDanhSach.SelectedItems.Count == 0) return;
            var lvi = lsvDanhSach.SelectedItems[0];
            txtMaNXB.Text = lvi.SubItems[0].Text;
            txtTenNXB.Text = lvi.SubItems[1].Text;
            txtDiaChi.Text = lvi.SubItems[2].Text;
        }

        // Click nút Thêm dữ liệu
        private void btnThemDL_Click(object sender, EventArgs e)
        {
            string ma = txtMaNXB.Text.Trim();
            string ten = txtTenNXB.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();

            if (string.IsNullOrWhiteSpace(ma) || string.IsNullOrWhiteSpace(ten))
            {
                MessageBox.Show("Vui lòng nhập đủ Mã NXB và Tên NXB.");
                return;
            }

            MoKetNoi();

            try
            {
                // Ưu tiên gọi Stored Procedure nếu đã tạo trong DB
                using (var cmd = new SqlCommand("dbo.ThemDuLieu", sqlCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@maNXB", SqlDbType.Char, 10).Value = ma;
                    cmd.Parameters.Add("@tenNXB", SqlDbType.NVarChar, 100).Value = ten;
                    cmd.Parameters.Add("@diaChi", SqlDbType.NVarChar, 500).Value = diaChi;

                    int kq = cmd.ExecuteNonQuery();
                    if (kq > 0)
                        MessageBox.Show("Thêm dữ liệu thành công (Stored Procedure)!");
                }
            }
            catch (SqlException ex) when (ex.Number == 2812) // 2812: không tìm thấy stored procedure
            {
                // Nếu chưa tạo SP, fallback sang INSERT trực tiếp
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.NhaXuatBan (NXB, TenNXB, DiaChi) VALUES (@ma, @ten, @dc);", sqlCon))
                {
                    cmd.Parameters.Add("@ma", SqlDbType.Char, 10).Value = ma;
                    cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 100).Value = ten;
                    cmd.Parameters.Add("@dc", SqlDbType.NVarChar, 500).Value = diaChi;

                    int kq = cmd.ExecuteNonQuery();
                    if (kq > 0)
                        MessageBox.Show("Thêm dữ liệu thành công (INSERT trực tiếp)!");
                }
            }

            // Refresh danh sách + clear input
            HienThiDanhSachNXB();
            txtMaNXB.Text = txtTenNXB.Text = txtDiaChi.Text = string.Empty;
            txtMaNXB.Focus();
        }
    }
}
