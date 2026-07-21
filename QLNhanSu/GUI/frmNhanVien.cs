using System;
using System.Windows.Forms;
using QLNhanSu.BUS;
using QLNhanSu.DTO;

namespace QLNhanSu.GUI
{
    public partial class frmNhanVien : Form
    {
        private NhanVienBUS bus = new NhanVienBUS();
        private PhongBanBUS phongBanBUS = new PhongBanBUS();
        private ChucVuBUS chucVuBUS = new ChucVuBUS();

        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            try
            {
                cboGioiTinh.Items.Clear();
                cboGioiTinh.Items.Add("Nam");
                cboGioiTinh.Items.Add("Nữ");

                LoadPhongBan();
                LoadChucVu();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải dữ liệu nhân viên:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadPhongBan()
        {
            var dt = phongBanBUS.GetPhongBan();
            cboPhongBan.DataSource = dt;
            cboPhongBan.DisplayMember = "TenPhong";
            cboPhongBan.ValueMember = "MaPhong";
        }

        private void LoadChucVu()
        {
            var dt = chucVuBUS.GetChucVu();
            cboChucVu.DataSource = dt;
            cboChucVu.DisplayMember = "TenChucVu";
            cboChucVu.ValueMember = "MaChucVu";
        }

        private void LoadData()
        {
            try
            {
                dgvNhanVien.DataSource = bus.GetNhanVien();

                if (dgvNhanVien.Columns.Contains("MaNV"))
                    dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";

                if (dgvNhanVien.Columns.Contains("HoTen"))
                    dgvNhanVien.Columns["HoTen"].HeaderText = "Họ tên";

                if (dgvNhanVien.Columns.Contains("NgaySinh"))
                    dgvNhanVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";

                if (dgvNhanVien.Columns.Contains("GioiTinh"))
                    dgvNhanVien.Columns["GioiTinh"].HeaderText = "Giới tính";

                if (dgvNhanVien.Columns.Contains("DiaChi"))
                    dgvNhanVien.Columns["DiaChi"].HeaderText = "Địa chỉ";

                if (dgvNhanVien.Columns.Contains("SDT"))
                    dgvNhanVien.Columns["SDT"].HeaderText = "SĐT";

                if (dgvNhanVien.Columns.Contains("Email"))
                    dgvNhanVien.Columns["Email"].HeaderText = "Email";

                if (dgvNhanVien.Columns.Contains("NgayVaoLam"))
                    dgvNhanVien.Columns["NgayVaoLam"].HeaderText = "Ngày vào làm";

                if (dgvNhanVien.Columns.Contains("LuongCoBan"))
                    dgvNhanVien.Columns["LuongCoBan"].HeaderText = "Lương cơ bản";

                if (dgvNhanVien.Columns.Contains("TenPhong"))
                    dgvNhanVien.Columns["TenPhong"].HeaderText = "Phòng ban";

                if (dgvNhanVien.Columns.Contains("TenChucVu"))
                    dgvNhanVien.Columns["TenChucVu"].HeaderText = "Chức vụ";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi hiển thị dữ liệu:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

                txtMaNV.Text = row.Cells["MaNV"].Value?.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
                cboGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
                txtSDT.Text = row.Cells["SDT"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtLuongCoBan.Text = row.Cells["LuongCoBan"].Value?.ToString();

                if (row.Cells["NgaySinh"].Value != null)
                {
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                }

                if (row.Cells["NgayVaoLam"].Value != null)
                {
                    dtpNgayVaoLam.Value = Convert.ToDateTime(row.Cells["NgayVaoLam"].Value);
                }

                if (row.Cells["MaPhong"].Value != null && row.Cells["MaPhong"].Value != DBNull.Value)
                {
                    cboPhongBan.SelectedValue = Convert.ToInt32(row.Cells["MaPhong"].Value);
                }

                if (row.Cells["MaChucVu"].Value != null && row.Cells["MaChucVu"].Value != DBNull.Value)
                {
                    cboChucVu.SelectedValue = Convert.ToInt32(row.Cells["MaChucVu"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi lấy thông tin nhân viên:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHoTen.Focus();
                    return;
                }

                NhanVienDTO nv = new NhanVienDTO
                {
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = cboGioiTinh.SelectedItem?.ToString(),
                    DiaChi = txtDiaChi.Text.Trim(),
                    SDT = txtSDT.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    NgayVaoLam = dtpNgayVaoLam.Value,
                    LuongCoBan = decimal.TryParse(txtLuongCoBan.Text, out decimal luong) ? luong : 0,
                    MaPhong = cboPhongBan.SelectedValue != null ? Convert.ToInt32(cboPhongBan.SelectedValue) : 0,
                    MaChucVu = cboChucVu.SelectedValue != null ? Convert.ToInt32(cboChucVu.SelectedValue) : 0
                };

                if (bus.Them(nv) > 0)
                {
                    MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Thêm nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm nhân viên:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHoTen.Focus();
                    return;
                }

                NhanVienDTO nv = new NhanVienDTO
                {
                    MaNV = Convert.ToInt32(txtMaNV.Text),
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = cboGioiTinh.SelectedItem?.ToString(),
                    DiaChi = txtDiaChi.Text.Trim(),
                    SDT = txtSDT.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    NgayVaoLam = dtpNgayVaoLam.Value,
                    LuongCoBan = decimal.TryParse(txtLuongCoBan.Text, out decimal luong) ? luong : 0,
                    MaPhong = cboPhongBan.SelectedValue != null ? Convert.ToInt32(cboPhongBan.SelectedValue) : 0,
                    MaChucVu = cboChucVu.SelectedValue != null ? Convert.ToInt32(cboChucVu.SelectedValue) : 0
                };

                if (bus.Sua(nv) > 0)
                {
                    MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Cập nhật nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật nhân viên:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa nhân viên này?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    int maNV = Convert.ToInt32(txtMaNV.Text);
                    if (bus.Xoa(maNV) > 0)
                    {
                        MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        LamMoi();
                    }
                    else
                    {
                        MessageBox.Show("Xóa nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa nhân viên:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtDiaChi.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtLuongCoBan.Clear();
            cboGioiTinh.SelectedIndex = -1;
            dtpNgaySinh.Value = DateTime.Now;
            dtpNgayVaoLam.Value = DateTime.Now;
            if (cboPhongBan.Items.Count > 0) cboPhongBan.SelectedIndex = 0;
            if (cboChucVu.Items.Count > 0) cboChucVu.SelectedIndex = 0;
        }

        private void groupBoxThongTin_Enter(object sender, EventArgs e)
        {

        }
    }
}
