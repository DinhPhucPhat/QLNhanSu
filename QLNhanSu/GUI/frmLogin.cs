using System;
using System.Data;
using System.Windows.Forms;
using QLNhanSu.BUS;
using QLNhanSu.Common;

namespace QLNhanSu.GUI
{
    public partial class frmLogin : Form
    {
        LoginBUS bus = new LoginBUS();

        public frmLogin()
        {
            InitializeComponent();
        }


        // =========================================================
        // HIỂN THỊ / ẨN MẬT KHẨU
        // =========================================================

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !chkShow.Checked;
        }


        // =========================================================
        // THOÁT CHƯƠNG TRÌNH
        // =========================================================

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                ) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }


        // =========================================================
        // ĐĂNG NHẬP
        // =========================================================

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Lấy thông tin đăng nhập
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();


            // =====================================================
            // KIỂM TRA TÊN ĐĂNG NHẬP
            // =====================================================

            if (user == "")
            {
                MessageBox.Show(
                    "Vui lòng nhập tên đăng nhập!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtUser.Focus();
                return;
            }


            // =====================================================
            // KIỂM TRA MẬT KHẨU
            // =====================================================

            if (pass == "")
            {
                MessageBox.Show(
                    "Vui lòng nhập mật khẩu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPass.Focus();
                return;
            }


            // =====================================================
            // KIỂM TRA ĐĂNG NHẬP
            // =====================================================

            DataTable dt = bus.DangNhap(user, pass);


            // =====================================================
            // ĐĂNG NHẬP THÀNH CÔNG
            // =====================================================

            if (dt != null && dt.Rows.Count > 0)
            {
                // ================================================
                // LƯU THÔNG TIN NGƯỜI ĐĂNG NHẬP
                // ================================================

                CurrentUser.TenDangNhap =
                    dt.Rows[0]["TenDangNhap"].ToString();

                CurrentUser.VaiTro =
                    dt.Rows[0]["VaiTro"].ToString().Trim();


                // ================================================
                // LƯU MÃ NHÂN VIÊN
                // ================================================

                if (dt.Rows[0]["MaNV"] != DBNull.Value)
                {
                    CurrentUser.MaNV =
                        Convert.ToInt32(dt.Rows[0]["MaNV"]);
                }
                else
                {
                    CurrentUser.MaNV = 0;
                }


                // ================================================
                // MỞ FORM MAIN
                // ================================================

                frmMain f = new frmMain();

                // Ẩn Login
                this.Hide();

                // Mở Main
                f.ShowDialog();


                // ================================================
                // SAU KHI ĐĂNG XUẤT
                // QUAY LẠI LOGIN
                // ================================================

                this.Show();

                // Xóa mật khẩu
                txtPass.Clear();

                // Đưa con trỏ về tài khoản
                txtUser.Focus();


                // ================================================
                // XÓA THÔNG TIN USER
                // ================================================

                CurrentUser.Logout();
            }
            else
            {
                // ================================================
                // ĐĂNG NHẬP THẤT BẠI
                // ================================================

                MessageBox.Show(
                    "Sai tên đăng nhập hoặc mật khẩu!",
                    "Đăng nhập thất bại",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                txtPass.Clear();
                txtPass.Focus();
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}