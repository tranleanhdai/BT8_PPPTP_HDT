using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BT8_4
{
    public partial class Form1 : Form
    {
        private readonly string _connStr =
            "Server=DESKTOP-NG5TJ8L\\MSSQLSERVER01;Database=QuanLyBanSach;" +
            "User Id=sa;Password=123;Encrypt=False;TrustServerCertificate=True;";
        private SqlConnection _con;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadNXB();
        }

        private void OpenConn()
        {
            if (_con == null)
                _con = new SqlConnection(_connStr);
            if (_con.State == ConnectionState.Closed)
                _con.Open();
        }

        private void LoadNXB()
        {
            OpenConn();
            using (var cmd = new SqlCommand(
                "SELECT NXB, TenNXB, DiaChi FROM dbo.NhaXuatBan ORDER BY NXB;", _con))
            using (var r = cmd.ExecuteReader())
            {
                lsvNXB.Items.Clear();
                while (r.Read())
                {
                    var item = new ListViewItem(r.GetString(0).Trim());
                    item.SubItems.Add(r.GetString(1));
                    item.SubItems.Add(r.GetString(2));
                    lsvNXB.Items.Add(item);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lsvNXB.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 nhà xuất bản cần xóa!");
                return;
            }

            var ma = lsvNXB.SelectedItems[0].SubItems[0].Text;

            if (MessageBox.Show($"Bạn có chắc muốn xóa NXB {ma}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            OpenConn();

            try
            {
                using (var cmd = new SqlCommand("dbo.XoaNXB", _con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@maNXB", SqlDbType.Char, 10).Value = ma;

                    object o = cmd.ExecuteScalar(); // lấy RowsDeleted
                    int rows = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);

                    MessageBox.Show(rows > 0 ? "Xóa thành công!" : "Không tìm thấy bản ghi để xóa!");
                }
            }
            catch (SqlException ex) when (ex.Number == 2812) // SP không tồn tại
            {
                using (var cmd = new SqlCommand("DELETE FROM dbo.NhaXuatBan WHERE NXB=@ma", _con))
                {
                    cmd.Parameters.Add("@ma", SqlDbType.Char, 10).Value = ma;
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Xóa thành công! (trực tiếp)" : "Không tìm thấy bản ghi để xóa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

            LoadNXB();
        }
    }
}
