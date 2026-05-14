using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuanLyCafe
{
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
        }

        private void FormDangNhap_Load(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(matKhau))
            {
                lblThongBao.Text = "Vui lòng nhập đầy đủ thông tin!";
                return;
            }

            string hashed = HashHelper.SHA256(matKhau);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"SELECT ID, VaiTro, HoTen FROM NguoiDung 
                                   WHERE TenDangNhap = @Ten AND MatKhau = @MK AND TrangThai = 1";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Ten", tenDN);
                    cmd.Parameters.AddWithValue("@MK", hashed);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        Session.NguoiDungID = reader.GetInt32(0);
                        Session.VaiTro = reader.GetString(1);
                        Session.HoTen = reader.GetString(2);
                        Session.TenDangNhap = tenDN;

                        if (Session.VaiTro == "ThuNgan")
                        {
                            // Tạm thời chưa có FormThuNgan, sẽ tạo sau
                            MessageBox.Show("Đăng nhập thành công với vai trò Thu ngân! (Form thu ngân sẽ được tạo)");
                        }
                        else // QuanLy
                        {
                            MessageBox.Show("Đăng nhập thành công với vai trò Quản lý!");
                        }
                        this.Hide();
                    }
                    else
                    {
                        lblThongBao.Text = "Sai tên đăng nhập, mật khẩu hoặc tài khoản bị khóa!";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
                }
            }
        }
    }
}

