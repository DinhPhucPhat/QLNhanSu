using System;
using System.Data;
using System.Windows.Forms;
using QLNhanSu.BUS;
using QLNhanSu.DTO;

namespace QLNhanSu.GUI
{
    public partial class frmChamCong : Form
    {
        ChamCongBUS bus = new ChamCongBUS();
        NhanVienBUS nvBus = new NhanVienBUS();

        public frmChamCong()
        {
            InitializeComponent();
        }

        private void frmChamCong_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            LoadData();

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Có mặt");
            cboTrangThai.Items.Add("Nghỉ phép");
            cboTrangThai.Items.Add("Nghỉ ốm");
            cboTrangThai.Items.Add("Đi muộn");

            cboTrangThai.SelectedIndex = 0;
        }

        private void LoadNhanVien()
        {
            DataTable dt = nvBus.GetNhanVien();

            cboNhanVien.DataSource = dt;
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";
        }

        private void LoadData()
        {
            dgvChamCong.DataSource = bus.GetChamCong();

            dgvChamCong.Columns["MaChamCong"].HeaderText = "Mã CC";
            dgvChamCong.Columns["MaNV"].HeaderText = "Mã NV";
            dgvChamCong.Columns["HoTen"].HeaderText = "Họ tên";
            dgvChamCong.Columns["Ngay"].HeaderText = "Ngày";
            dgvChamCong.Columns["GioVao"].HeaderText = "Giờ vào";
            dgvChamCong.Columns["GioRa"].HeaderText = "Giờ ra";
            dgvChamCong.Columns["TrangThai"].HeaderText = "Trạng thái";

            dgvChamCong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dgvChamCong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtMaChamCong.Text =
                dgvChamCong.Rows[e.RowIndex].Cells["MaChamCong"].Value.ToString();

            cboNhanVien.SelectedValue =
                dgvChamCong.Rows[e.RowIndex].Cells["MaNV"].Value;

            dtNgay.Value = Convert.ToDateTime(
                dgvChamCong.Rows[e.RowIndex].Cells["Ngay"].Value);

            dtGioVao.Value = Convert.ToDateTime(
                dgvChamCong.Rows[e.RowIndex].Cells["GioVao"].Value);

            dtGioRa.Value = Convert.ToDateTime(
                dgvChamCong.Rows[e.RowIndex].Cells["GioRa"].Value);

            cboTrangThai.Text =
                dgvChamCong.Rows[e.RowIndex].Cells["TrangThai"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ChamCongDTO cc = new ChamCongDTO();

            cc.MaNV = Convert.ToInt32(cboNhanVien.SelectedValue);
            cc.Ngay = dtNgay.Value.Date;
            cc.GioVao = dtGioVao.Value;
            cc.GioRa = dtGioRa.Value;
            cc.TrangThai = cboTrangThai.Text;

            if (bus.Them(cc) > 0)
            {
                MessageBox.Show("Thêm thành công!");

                LoadData();
                LamMoi();
            }
            else
            {
                MessageBox.Show("Thêm thất bại!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaChamCong.Text == "")
            {
                MessageBox.Show("Vui lòng chọn dữ liệu.");
                return;
            }

            ChamCongDTO cc = new ChamCongDTO();

            cc.MaChamCong = int.Parse(txtMaChamCong.Text);
            cc.MaNV = Convert.ToInt32(cboNhanVien.SelectedValue);
            cc.Ngay = dtNgay.Value.Date;
            cc.GioVao = dtGioVao.Value;
            cc.GioRa = dtGioRa.Value;
            cc.TrangThai = cboTrangThai.Text;

            if (bus.Sua(cc) > 0)
            {
                MessageBox.Show("Cập nhật thành công!");

                LoadData();
                LamMoi();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaChamCong.Text == "")
            {
                MessageBox.Show("Vui lòng chọn dữ liệu.");
                return;
            }

            DialogResult rs = MessageBox.Show(
                "Bạn có muốn xóa không?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rs == DialogResult.Yes)
            {
                if (bus.Xoa(int.Parse(txtMaChamCong.Text)) > 0)
                {
                    MessageBox.Show("Xóa thành công!");

                    LoadData();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            txtMaChamCong.Clear();

            if (cboNhanVien.Items.Count > 0)
                cboNhanVien.SelectedIndex = 0;

            dtNgay.Value = DateTime.Now;
            dtGioVao.Value = DateTime.Now;
            dtGioRa.Value = DateTime.Now;

            cboTrangThai.SelectedIndex = 0;

            txtMaChamCong.Focus();
        }

        private void dgvChamCong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}