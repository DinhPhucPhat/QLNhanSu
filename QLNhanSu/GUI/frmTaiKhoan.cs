using System;
using System.Data;
using System.Windows.Forms;
using QLNhanSu.BUS;
using QLNhanSu.DTO;

namespace QLNhanSu.GUI
{
    public partial class frmTaiKhoan : Form
    {
        private TaiKhoanBUS bus = new TaiKhoanBUS();

        public frmTaiKhoan()
        {
            InitializeComponent();
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadData();

            cboVaiTro.Items.Clear();
            cboVaiTro.Items.Add("Admin");
            cboVaiTro.Items.Add("NhanVien");

            cboVaiTro.SelectedIndex = 1;

            LamMoi();
        }

        // ================= LOAD DATA =================

        private void LoadData()
        {
            try
            {
                dgvTaiKhoan.DataSource = bus.GetTaiKhoan();

                if (dgvTaiKhoan.Columns.Contains("TenDangNhap"))
                    dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";

                if (dgvTaiKhoan.Columns.Contains("MatKhau"))
                    dgvTaiKhoan.Columns["MatKhau"].HeaderText = "Mật khẩu";

                if (dgvTaiKhoan.Columns.Contains("VaiTro"))
                    dgvTaiKhoan.Columns["VaiTro"].HeaderText = "Vai trò";

                if (dgvTaiKhoan.Columns.Contains("MaNV"))
                    dgvTaiKhoan.Columns["MaNV"].HeaderText = "Mã nhân viên";

                dgvTaiKhoan.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải dữ liệu:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ================= CLICK DATA GRID =================

        private void dgvTaiKhoan_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row =
                    dgvTaiKhoan.Rows[e.RowIndex];

                txtTenDangNhap.Text =
                    row.Cells["TenDangNhap"].Value?.ToString() ?? "";

                txtMatKhau.Text =
                    row.Cells["MatKhau"].Value?.ToString() ?? "";

                cboVaiTro.Text =
                    row.Cells["VaiTro"].Value?.ToString() ?? "";

                txtMaNV.Text =
                    row.Cells["MaNV"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi chọn tài khoản:\n" + ex.Message);
            }
        }

        // ================= THÊM =================

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!");
                txtTenDangNhap.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!");
                txtMatKhau.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cboVaiTro.Text))
            {
                MessageBox.Show("Vui lòng chọn vai trò!");
                cboVaiTro.Focus();
                return;
            }

            TaiKhoanDTO tk = new TaiKhoanDTO();

            tk.TenDangNhap = txtTenDangNhap.Text.Trim();
            tk.MatKhau = txtMatKhau.Text.Trim();
            tk.VaiTro = cboVaiTro.Text.Trim();

            // Nếu không nhập mã nhân viên thì để NULL
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                tk.MaNV = null;
            }
            else
            {
                int maNV;

                if (!int.TryParse(txtMaNV.Text, out maNV))
                {
                    MessageBox.Show("Mã nhân viên phải là số!");
                    txtMaNV.Focus();
                    return;
                }

                tk.MaNV = maNV;
            }

            try
            {
                if (bus.Them(tk) > 0)
                {
                    MessageBox.Show(
                        "Thêm tài khoản thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadData();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Thêm tài khoản thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm tài khoản:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ================= SỬA =================

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!");
                return;
            }

            TaiKhoanDTO tk = new TaiKhoanDTO();

            tk.TenDangNhap = txtTenDangNhap.Text.Trim();
            tk.MatKhau = txtMatKhau.Text.Trim();
            tk.VaiTro = cboVaiTro.Text.Trim();

            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                tk.MaNV = null;
            }
            else
            {
                int maNV;

                if (!int.TryParse(txtMaNV.Text, out maNV))
                {
                    MessageBox.Show("Mã nhân viên phải là số!");
                    return;
                }

                tk.MaNV = maNV;
            }

            try
            {
                if (bus.Sua(tk) > 0)
                {
                    MessageBox.Show(
                        "Cập nhật tài khoản thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadData();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ================= XÓA =================

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa tài khoản này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                if (bus.Xoa(txtTenDangNhap.Text.Trim()) > 0)
                {
                    MessageBox.Show(
                        "Xóa tài khoản thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadData();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Xóa tài khoản thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xóa tài khoản:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ================= LÀM MỚI =================

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            txtMaNV.Clear();

            if (cboVaiTro.Items.Count > 0)
                cboVaiTro.SelectedIndex = 1;

            txtTenDangNhap.Focus();
        }

        private void panelInput_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}