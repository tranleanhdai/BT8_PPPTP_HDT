using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BT8_3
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
            if (_con == null) _con = new SqlConnection(_connStr);
            if (_con.State == ConnectionState.Closed) _con.Open();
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

        private void lsvNXB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvNXB.SelectedItems.Count == 0) return;
            var it = lsvNXB.SelectedItems[0];
            txtMa.Text = it.SubItems[0].Text;
            txtTen.Text = it.SubItems[1].Text;
            txtDiaChi.Text = it.SubItems[2].Text;
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            var ma = txtMa.Text.Trim();
            var ten = txtTen.Text.Trim();
            var diaChi = txtDiaChi.Text.Trim();

            if (string.IsNullOrWhiteSpace(ma))
            {
                MessageBox.Show("Vui lòng nhập Mã NXB.");
                txtMa.Focus();
                return;
            }

            OpenConn();

            using (var cmd = new SqlCommand("dbo.CapNhatThongTin", _con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@maNXB", SqlDbType.Char, 10).Value = ma;
                cmd.Parameters.Add("@tenNXB", SqlDbType.NVarChar, 100).Value = ten;
                cmd.Parameters.Add("@diaChi", SqlDbType.NVarChar, 500).Value = diaChi;

                object o = cmd.ExecuteScalar(); // lấy RowsAffected từ SELECT @@ROWCOUNT
                int rows = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);

                MessageBox.Show(rows > 0 ? "Cập nhật thành công!" : "Không có bản ghi nào được cập nhật.");
            }

            LoadNXB();
        }
    }
}
