using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BT_8
{
    public partial class Form1 : Form
    {
        private readonly string _connStr =
     "Server=DESKTOP-NG5TJ8L\\MSSQLSERVER01;Database=QuanLyBanSach;" +
     "User Id=sa;Password=123;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HienThiDanhSachNXB();
        }

        // Hiển thị danh sách nhà xuất bản vào ListView: lsvDanhSach
        private void HienThiDanhSachNXB()
        {
            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand("dbo.sp_HienThiNXB", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    lsvDanhSach.Items.Clear();
                    while (reader.Read())
                    {
                        string ma = reader.GetString(0).Trim();  // NXB
                        string ten = reader.GetString(1);        // TenNXB
                        string diaChi = reader.GetString(2);     // DiaChi

                        var lvi = new ListViewItem(ma);
                        lvi.SubItems.Add(ten);
                        lvi.SubItems.Add(diaChi);
                        lsvDanhSach.Items.Add(lvi);
                    }
                }
            }
        }

        private void lsvDanhSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvDanhSach.SelectedItems.Count == 0) return;
            var lvi = lsvDanhSach.SelectedItems[0];
            string ma = lvi.SubItems[0].Text;
            HienThiThongTinNXBTheoMa(ma);
        }

        // Hiển thị chi tiết NXB theo mã lên 3 textbox: txtMaNXB, txtTenNXB, txtDiaChi
        private void HienThiThongTinNXBTheoMa(string maNXB)
        {
            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand("dbo.sp_HienThiChiTietNXB", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MaNXB", SqlDbType.Char, 10) { Value = maNXB });
                con.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    txtMaNXB.Text = txtTenNXB.Text = txtDiaChi.Text = string.Empty;

                    if (reader.Read())
                    {
                        txtMaNXB.Text = reader.GetString(0).Trim();
                        txtTenNXB.Text = reader.GetString(1);
                        txtDiaChi.Text = reader.GetString(2);
                    }
                }
            }
        }
    }
}
