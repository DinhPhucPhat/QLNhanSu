using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using QLNhanSu.BUS;
using QLNhanSu.DTO;

namespace QLNhanSu.GUI
{
    public partial class frmBangLuong : Form
    {
        private LuongBUS bus = new LuongBUS();
        private NhanVienBUS nvBUS = new NhanVienBUS();

        public frmBangLuong()
        {
            InitializeComponent();
        }

        // =====================================================
        // FORM LOAD
        // =====================================================

        private void frmBangLuong_Load(object sender, EventArgs e)
        {
            try
            {
                LoadNhanVien();
                LoadData();

                nudThang.Value = DateTime.Now.Month;
                nudNam.Value = DateTime.Now.Year;

                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu bảng lương!\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // LOAD NHÂN VIÊN
        // =====================================================

        private void LoadNhanVien()
        {
            DataTable dt = nvBUS.GetNhanVien();

            if (dt == null || dt.Rows.Count == 0)
            {
                cboNhanVien.DataSource = null;
                return;
            }

            cboNhanVien.DataSource = dt;
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";
            cboNhanVien.SelectedIndex = 0;
        }

        // =====================================================
        // LOAD DỮ LIỆU
        // =====================================================

        private void LoadData()
        {
            DataTable dt = bus.GetLuong();

            dgvBangLuong.DataSource = dt;

            if (dgvBangLuong.Columns.Count == 0)
                return;

            // Đổi tên cột
            if (dgvBangLuong.Columns.Contains("MaLuong"))
                dgvBangLuong.Columns["MaLuong"].HeaderText = "Mã lương";

            if (dgvBangLuong.Columns.Contains("MaNV"))
                dgvBangLuong.Columns["MaNV"].HeaderText = "Mã NV";

            if (dgvBangLuong.Columns.Contains("HoTen"))
                dgvBangLuong.Columns["HoTen"].HeaderText = "Họ tên";

            if (dgvBangLuong.Columns.Contains("Thang"))
                dgvBangLuong.Columns["Thang"].HeaderText = "Tháng";

            if (dgvBangLuong.Columns.Contains("Nam"))
                dgvBangLuong.Columns["Nam"].HeaderText = "Năm";

            if (dgvBangLuong.Columns.Contains("LuongCoBan"))
                dgvBangLuong.Columns["LuongCoBan"].HeaderText = "Lương cơ bản";

            if (dgvBangLuong.Columns.Contains("PhuCap"))
                dgvBangLuong.Columns["PhuCap"].HeaderText = "Phụ cấp";

            if (dgvBangLuong.Columns.Contains("Thuong"))
                dgvBangLuong.Columns["Thuong"].HeaderText = "Thưởng";

            if (dgvBangLuong.Columns.Contains("KhauTru"))
                dgvBangLuong.Columns["KhauTru"].HeaderText = "Khấu trừ";

            if (dgvBangLuong.Columns.Contains("TongLuong"))
                dgvBangLuong.Columns["TongLuong"].HeaderText = "Tổng lương";

            // Căn chỉnh
            dgvBangLuong.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvBangLuong.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvBangLuong.MultiSelect = false;

            dgvBangLuong.ReadOnly = true;

            dgvBangLuong.AllowUserToAddRows = false;

            dgvBangLuong.AllowUserToDeleteRows = false;

            dgvBangLuong.RowHeadersVisible = false;

            dgvBangLuong.EnableHeadersVisualStyles = false;

            dgvBangLuong.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 64, 175);

            dgvBangLuong.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvBangLuong.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvBangLuong.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvBangLuong.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvBangLuong.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvBangLuong.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgvBangLuong.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvBangLuong.RowTemplate.Height = 35;

            // Format tiền
            if (dgvBangLuong.Columns.Contains("LuongCoBan"))
                dgvBangLuong.Columns["LuongCoBan"].DefaultCellStyle.Format = "N0";

            if (dgvBangLuong.Columns.Contains("PhuCap"))
                dgvBangLuong.Columns["PhuCap"].DefaultCellStyle.Format = "N0";

            if (dgvBangLuong.Columns.Contains("Thuong"))
                dgvBangLuong.Columns["Thuong"].DefaultCellStyle.Format = "N0";

            if (dgvBangLuong.Columns.Contains("KhauTru"))
                dgvBangLuong.Columns["KhauTru"].DefaultCellStyle.Format = "N0";

            if (dgvBangLuong.Columns.Contains("TongLuong"))
                dgvBangLuong.Columns["TongLuong"].DefaultCellStyle.Format = "N0";
        }

        // =====================================================
        // LẤY GIÁ TRỊ DECIMAL
        // =====================================================

        private bool TryGetDecimal(
            TextBox txt,
            string tenTruong,
            out decimal value)
        {
            value = 0;

            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập " + tenTruong + "!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txt.Focus();
                return false;
            }

            if (!decimal.TryParse(
                txt.Text.Replace(",", ""),
                out value))
            {
                MessageBox.Show(
                    tenTruong + " không hợp lệ!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txt.Focus();
                return false;
            }

            if (value < 0)
            {
                MessageBox.Show(
                    tenTruong + " không được âm!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txt.Focus();
                return false;
            }

            return true;
        }

        // =====================================================
        // TÍNH LƯƠNG
        // =====================================================

        private void btnTinhLuong_Click(object sender, EventArgs e)
        {
            decimal luongCB;
            decimal phuCap;
            decimal thuong;
            decimal khauTru;

            if (!TryGetDecimal(
                txtLuongCoBan,
                "lương cơ bản",
                out luongCB))
                return;

            if (!TryGetDecimal(
                txtPhuCap,
                "phụ cấp",
                out phuCap))
                return;

            if (!TryGetDecimal(
                txtThuong,
                "thưởng",
                out thuong))
                return;

            if (!TryGetDecimal(
                txtKhauTru,
                "khấu trừ",
                out khauTru))
                return;

            decimal tongLuong =
                luongCB +
                phuCap +
                thuong -
                khauTru;

            txtTongLuong.Text =
                tongLuong.ToString("N0");

            lblTongLuong.Text =
                tongLuong.ToString("N0") + " VNĐ";
        }

        // =====================================================
        // THÊM
        // =====================================================

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn nhân viên!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            decimal luongCB;
            decimal phuCap;
            decimal thuong;
            decimal khauTru;

            if (!TryGetDecimal(
                txtLuongCoBan,
                "lương cơ bản",
                out luongCB))
                return;

            if (!TryGetDecimal(
                txtPhuCap,
                "phụ cấp",
                out phuCap))
                return;

            if (!TryGetDecimal(
                txtThuong,
                "thưởng",
                out thuong))
                return;

            if (!TryGetDecimal(
                txtKhauTru,
                "khấu trừ",
                out khauTru))
                return;

            decimal tongLuong =
                luongCB +
                phuCap +
                thuong -
                khauTru;

            txtTongLuong.Text =
                tongLuong.ToString("N0");

            LuongDTO l = new LuongDTO();

            l.MaNV =
                Convert.ToInt32(cboNhanVien.SelectedValue);

            l.Thang =
                Convert.ToInt32(nudThang.Value);

            l.Nam =
                Convert.ToInt32(nudNam.Value);

            l.LuongCoBan = luongCB;
            l.PhuCap = phuCap;
            l.Thuong = thuong;
            l.KhauTru = khauTru;
            l.TongLuong = tongLuong;

            try
            {
                if (bus.Them(l) > 0)
                {
                    MessageBox.Show(
                        "Thêm bảng lương thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadData();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show(
                        "Thêm bảng lương thất bại!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi thêm bảng lương:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // SỬA
        // =====================================================

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLuong.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn bảng lương cần sửa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            decimal luongCB;
            decimal phuCap;
            decimal thuong;
            decimal khauTru;

            if (!TryGetDecimal(
                txtLuongCoBan,
                "lương cơ bản",
                out luongCB))
                return;

            if (!TryGetDecimal(
                txtPhuCap,
                "phụ cấp",
                out phuCap))
                return;

            if (!TryGetDecimal(
                txtThuong,
                "thưởng",
                out thuong))
                return;

            if (!TryGetDecimal(
                txtKhauTru,
                "khấu trừ",
                out khauTru))
                return;

            decimal tongLuong =
                luongCB +
                phuCap +
                thuong -
                khauTru;

            LuongDTO l = new LuongDTO();

            l.MaLuong =
                Convert.ToInt32(txtMaLuong.Text);

            l.MaNV =
                Convert.ToInt32(cboNhanVien.SelectedValue);

            l.Thang =
                Convert.ToInt32(nudThang.Value);

            l.Nam =
                Convert.ToInt32(nudNam.Value);

            l.LuongCoBan = luongCB;
            l.PhuCap = phuCap;
            l.Thuong = thuong;
            l.KhauTru = khauTru;
            l.TongLuong = tongLuong;

            try
            {
                if (bus.Sua(l) > 0)
                {
                    MessageBox.Show(
                        "Cập nhật bảng lương thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadData();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show(
                        "Cập nhật thất bại!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi cập nhật:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // XÓA
        // =====================================================

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLuong.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn bảng lương cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result =
                MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa bảng lương này không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                int maLuong =
                    Convert.ToInt32(txtMaLuong.Text);

                if (bus.Xoa(maLuong) > 0)
                {
                    MessageBox.Show(
                        "Xóa bảng lương thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadData();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show(
                        "Xóa thất bại!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi xóa:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // CLICK DATA GRID VIEW
        // =====================================================

        private void dgvBangLuong_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row =
                    dgvBangLuong.Rows[e.RowIndex];

                txtMaLuong.Text =
                    Convert.ToString(
                        row.Cells["MaLuong"].Value);

                if (row.Cells["MaNV"].Value != null)
                {
                    cboNhanVien.SelectedValue =
                        Convert.ToInt32(
                            row.Cells["MaNV"].Value);
                }

                nudThang.Value =
                    Convert.ToDecimal(
                        row.Cells["Thang"].Value);

                nudNam.Value =
                    Convert.ToDecimal(
                        row.Cells["Nam"].Value);

                txtLuongCoBan.Text =
                    Convert.ToDecimal(
                        row.Cells["LuongCoBan"].Value)
                    .ToString("N0");

                txtPhuCap.Text =
                    Convert.ToDecimal(
                        row.Cells["PhuCap"].Value)
                    .ToString("N0");

                txtThuong.Text =
                    Convert.ToDecimal(
                        row.Cells["Thuong"].Value)
                    .ToString("N0");

                txtKhauTru.Text =
                    Convert.ToDecimal(
                        row.Cells["KhauTru"].Value)
                    .ToString("N0");

                txtTongLuong.Text =
                    Convert.ToDecimal(
                        row.Cells["TongLuong"].Value)
                    .ToString("N0");

                lblTongLuong.Text =
                    txtTongLuong.Text + " VNĐ";
            }
            catch
            {
                // Không làm chương trình bị crash khi click dòng lỗi
            }
        }

        // =====================================================
        // LÀM MỚI
        // =====================================================

        private void btnLamMoi_Click(
            object sender,
            EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            txtMaLuong.Clear();

            if (cboNhanVien.Items.Count > 0)
                cboNhanVien.SelectedIndex = 0;

            nudThang.Value =
                DateTime.Now.Month;

            nudNam.Value =
                DateTime.Now.Year;

            txtLuongCoBan.Clear();
            txtPhuCap.Clear();
            txtThuong.Clear();
            txtKhauTru.Clear();
            txtTongLuong.Clear();

            lblTongLuong.Text =
                "0 VNĐ";

            dgvBangLuong.ClearSelection();

            txtLuongCoBan.Focus();
        }

        // =====================================================
        // NHẬP SỐ - CHỈ CHO PHÉP NHẬP SỐ
        // =====================================================

        private void txtSo_KeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}