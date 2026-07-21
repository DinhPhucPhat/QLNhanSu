using System;
using System.Drawing;
using System.Windows.Forms;
using QLNhanSu.Common;

namespace QLNhanSu.GUI
{
    public partial class frmMain : Form
    {
        private Form currentForm;
        private Button currentButton;
        private bool isLoggingOut = false;

        // Màu giao diện
        private Color menuColor = Color.FromArgb(30, 41, 59);
        private Color activeColor = Color.FromArgb(37, 99, 235);
        private Color hoverColor = Color.FromArgb(51, 65, 85);

        public frmMain()
        {
            InitializeComponent();

            // Cấu hình giao diện
            SetupUI();

            // Phân quyền
            PhanQuyen();

            // Mở Dashboard mặc định
            OpenChildForm(new frmDashboard(), btnDashboard);
        }

        // =========================================================
        // CẤU HÌNH GIAO DIỆN
        // =========================================================

        private void SetupUI()
        {
            // Form
            this.Text = "Hệ thống quản lý nhân sự";
            this.BackColor = Color.FromArgb(241, 245, 249);

            // Menu
            pnlMenu.BackColor = menuColor;

            // Header
            pnlTop.BackColor = Color.White;

            // Tiêu đề
            label1.ForeColor = Color.FromArgb(15, 23, 42);

            label1.Font = new Font(
                "Segoe UI",
                16,
                FontStyle.Bold
            );

            // Cấu hình các nút
            ConfigureButton(btnDashboard);
            ConfigureButton(btnNhanVien);
            ConfigureButton(btnPhongBan);
            ConfigureButton(btnChucVu);
            ConfigureButton(btnChamCong);
            ConfigureButton(btnBangLuong);
            ConfigureButton(btnTaiKhoan);
            ConfigureButton(button8);

            // Hiển thị thông tin user
            lblUser.ForeColor = Color.FromArgb(15, 23, 42);
            lblRole.ForeColor = Color.FromArgb(100, 116, 139);

            lblUser.Font = new Font(
                "Segoe UI",
                10,
                FontStyle.Bold
            );

            lblRole.Font = new Font(
                "Segoe UI",
                9,
                FontStyle.Regular
            );
        }

        // =========================================================
        // CẤU HÌNH BUTTON
        // =========================================================

        private void ConfigureButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.BackColor = menuColor;
            btn.ForeColor = Color.White;

            btn.Font = new Font(
                "Segoe UI",
                10,
                FontStyle.Regular
            );

            btn.TextAlign = ContentAlignment.MiddleLeft;

            btn.Padding = new Padding(20, 0, 0, 0);

            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += Button_MouseEnter;
            btn.MouseLeave += Button_MouseLeave;
        }

        // =========================================================
        // HIỆU ỨNG HOVER
        // =========================================================

        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (btn != currentButton)
            {
                btn.BackColor = hoverColor;
            }
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (btn != currentButton)
            {
                btn.BackColor = menuColor;
            }
        }

        // =========================================================
        // NÚT ĐANG ĐƯỢC CHỌN
        // =========================================================

        private void ActivateButton(Button btn)
        {
            if (btn == null)
                return;

            // Reset button cũ
            if (currentButton != null)
            {
                currentButton.BackColor = menuColor;
                currentButton.ForeColor = Color.White;
            }

            // Active button mới
            currentButton = btn;

            currentButton.BackColor = activeColor;
            currentButton.ForeColor = Color.White;
        }

        // =========================================================
        // PHÂN QUYỀN
        // =========================================================

        private void PhanQuyen()
        {
            // =========================================================
            // HIỂN THỊ THÔNG TIN NGƯỜI ĐĂNG NHẬP
            // =========================================================

            lblUser.Text = "👤 " + CurrentUser.TenDangNhap;
            lblRole.Text = "🔐 " + CurrentUser.VaiTro;


            // =========================================================
            // MẶC ĐỊNH ẨN TOÀN BỘ CHỨC NĂNG QUẢN LÝ
            // =========================================================

            btnNhanVien.Visible = false;
            btnPhongBan.Visible = false;
            btnChucVu.Visible = false;
            btnChamCong.Visible = false;
            btnBangLuong.Visible = false;
            btnTaiKhoan.Visible = false;


            // =========================================================
            // ADMIN
            // =========================================================

            if (CurrentUser.IsAdmin)
            {
                btnNhanVien.Visible = true;
                btnPhongBan.Visible = true;
                btnChucVu.Visible = true;
                btnChamCong.Visible = true;
                btnBangLuong.Visible = true;
                btnTaiKhoan.Visible = true;

                return;
            }


            // =========================================================
            // NHÂN VIÊN
            // =========================================================

            if (CurrentUser.IsNhanVien)
            {
                // Nhân viên chỉ được xem Dashboard
                // và sử dụng Đăng xuất

                return;
            }


            // =========================================================
            // VAI TRÒ KHÔNG HỢP LỆ
            // =========================================================

            MessageBox.Show(
                "Tài khoản chưa được phân quyền hợp lệ!",
                "Cảnh báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        // =========================================================
        // MỞ FORM CON
        // =========================================================

        private void OpenChildForm(Form childForm, Button activeButton = null)
        {
            try
            {
                if (currentForm != null)
                {
                    currentForm.Close();
                    currentForm.Dispose();
                }

                currentForm = childForm;

                childForm.TopLevel = false;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.Dock = DockStyle.Fill;

                pnlContent.Controls.Clear();

                pnlContent.Controls.Add(childForm);

                childForm.BringToFront();
                childForm.Show();

                if (activeButton != null)
                {
                    ActivateButton(activeButton);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể mở chức năng này!\n\n" +
                    "Chi tiết lỗi:\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // DASHBOARD
        // =========================================================

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            OpenChildForm(
                new frmDashboard(),
                btnDashboard
            );
        }

        // =========================================================
        // NHÂN VIÊN
        // =========================================================

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(
                new frmNhanVien(),
                btnNhanVien
            );
        }

        // =========================================================
        // PHÒNG BAN
        // =========================================================

        private void btnPhongBan_Click(object sender, EventArgs e)
        {
            OpenChildForm(
                new frmPhongBan(),
                btnPhongBan
            );
        }

        // =========================================================
        // CHỨC VỤ
        // =========================================================

        private void btnChucVu_Click(object sender, EventArgs e)
        {
            OpenChildForm(
                new frmChucVu(),
                btnChucVu
            );
        }

        // =========================================================
        // CHẤM CÔNG
        // =========================================================

        private void btnChamCong_Click(object sender, EventArgs e)
        {
            OpenChildForm(
                new frmChamCong(),
                btnChamCong
            );
        }

        // =========================================================
        // BẢNG LƯƠNG
        // =========================================================

        private void btnBangLuong_Click(object sender, EventArgs e)
        {
            OpenChildForm(
                new frmBangLuong(),
                btnBangLuong
            );
        }

        // =========================================================
        // TÀI KHOẢN
        // =========================================================

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            OpenChildForm(
                new frmTaiKhoan(),
                btnTaiKhoan
            );
        }

        // =========================================================
        // ĐĂNG XUẤT
        // =========================================================

        private void button8_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất không?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                isLoggingOut = true;

                // Xóa thông tin người đăng nhập
                CurrentUser.Logout();

                // Đóng Form Main
                this.Close();
            }
        }

        // =========================================================
        // ĐÓNG FORM MAIN
        // =========================================================

        private void frmMain_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (!isLoggingOut)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn thoát chương trình không?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                    return;
                }

                Application.Exit();
            }
        }
    }
}