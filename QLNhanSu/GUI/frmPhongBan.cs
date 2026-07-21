using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLNhanSu.BUS;
using QLNhanSu.DTO;

namespace QLNhanSu.GUI
{
    public partial class frmPhongBan : Form
    {
        private PhongBanBUS bus = new PhongBanBUS();

        public frmPhongBan()
        {
            InitializeComponent();

            // Gắn sự kiện bằng code
            Load += frmPhongBan_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            dgvPhongBan.CellClick += dgvPhongBan_CellClick;
        }

        // ============================
        // LOAD FORM
        // ============================
        private void frmPhongBan_Load(object sender, EventArgs e)
        {
            LoadData();
            LamMoi();
        }

        // ============================
        // LOAD DATA
        // ============================
        private void LoadData()
        {
            try
            {
                DataTable dt = bus.GetPhongBan();

                dgvPhongBan.DataSource = dt;

                if (dgvPhongBan.Columns.Contains("MaPhong"))
                    dgvPhongBan.Columns["MaPhong"].HeaderText = "Mã phòng";

                if (dgvPhongBan.Columns.Contains("TenPhong"))
                    dgvPhongBan.Columns["TenPhong"].HeaderText = "Tên phòng";

                if (dgvPhongBan.Columns.Contains("MoTa"))
                    dgvPhongBan.Columns["MoTa"].HeaderText = "Mô tả";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu phòng ban!\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ============================
        // CLICK DATAGRIDVIEW
        // ============================
        private void dgvPhongBan_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row =
                    dgvPhongBan.Rows[e.RowIndex];

                txtMaPhong.Text =
                    row.Cells["MaPhong"].Value?.ToString() ?? "";

                txtTenPhong.Text =
                    row.Cells["TenPhong"].Value?.ToString() ?? "";

                txtMoTa.Text =
                    row.Cells["MoTa"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể lấy thông tin phòng ban!\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ============================
        // THÊM PHÒNG BAN
        // ============================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenPhong.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên phòng ban!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtTenPhong.Focus();
                return;
            }

            try
            {
                PhongBanDTO pb = new PhongBanDTO();

                pb.TenPhong = txtTenPhong.Text.Trim();
                pb.MoTa = txtMoTa.Text.Trim();

                int result = bus.Them(pb);

                if (result > 0)
                {
                    MessageBox.Show(
                        "Thêm phòng ban thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadData();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show(
                        "Thêm phòng ban thất bại!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi thêm phòng ban!\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ============================
        // SỬA PHÒNG BAN
        // ============================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPhong.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn phòng ban cần sửa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenPhong.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên phòng ban!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtTenPhong.Focus();
                return;
            }

            try
            {
                PhongBanDTO pb = new PhongBanDTO();

                pb.MaPhong = Convert.ToInt32(txtMaPhong.Text);
                pb.TenPhong = txtTenPhong.Text.Trim();
                pb.MoTa = txtMoTa.Text.Trim();

                int result = bus.Sua(pb);

                if (result > 0)
                {
                    MessageBox.Show(
                        "Cập nhật phòng ban thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadData();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show(
                        "Cập nhật phòng ban thất bại!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi cập nhật phòng ban!\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ============================
        // XÓA PHÒNG BAN
        // ============================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPhong.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn phòng ban cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa phòng ban này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                int maPhong = Convert.ToInt32(txtMaPhong.Text);

                int deleteResult = bus.Xoa(maPhong);

                if (deleteResult > 0)
                {
                    MessageBox.Show(
                        "Xóa phòng ban thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadData();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show(
                        "Không thể xóa phòng ban!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi xóa phòng ban!\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ============================
        // LÀM MỚI
        // ============================
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            LoadData();
        }

        // ============================
        // XÓA DỮ LIỆU Ô NHẬP
        // ============================
        private void LamMoi()
        {
            txtMaPhong.Clear();
            txtTenPhong.Clear();
            txtMoTa.Clear();

            txtTenPhong.Focus();

            dgvPhongBan.ClearSelection();
        }
    }
}