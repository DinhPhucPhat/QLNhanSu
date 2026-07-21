using System;
using System.Data;
using System.Windows.Forms;
using QLNhanSu.BUS;
using QLNhanSu.DTO;

namespace QLNhanSu.GUI
{
    public partial class frmChucVu : Form
    {
        ChucVuBUS bus = new ChucVuBUS();

        public frmChucVu()
        {
            InitializeComponent();
        }

        private void frmChucVu_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvChucVu.DataSource = bus.GetChucVu();

            dgvChucVu.Columns["MaChucVu"].HeaderText = "Mã chức vụ";
            dgvChucVu.Columns["TenChucVu"].HeaderText = "Tên chức vụ";
            dgvChucVu.Columns["PhuCap"].HeaderText = "Phụ cấp";

            dgvChucVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dgvChucVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaChucVu.Text = dgvChucVu.Rows[e.RowIndex].Cells["MaChucVu"].Value.ToString();
                txtTenChucVu.Text = dgvChucVu.Rows[e.RowIndex].Cells["TenChucVu"].Value.ToString();
                txtPhuCap.Text = dgvChucVu.Rows[e.RowIndex].Cells["PhuCap"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ChucVuDTO cv = new ChucVuDTO();

            cv.TenChucVu = txtTenChucVu.Text.Trim();
            cv.PhuCap = decimal.Parse(txtPhuCap.Text);

            if (bus.Them(cv) > 0)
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
            ChucVuDTO cv = new ChucVuDTO();

            cv.MaChucVu = int.Parse(txtMaChucVu.Text);
            cv.TenChucVu = txtTenChucVu.Text.Trim();
            cv.PhuCap = decimal.Parse(txtPhuCap.Text);

            if (bus.Sua(cv) > 0)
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
            if (MessageBox.Show("Bạn có chắc muốn xóa?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (bus.Xoa(int.Parse(txtMaChucVu.Text)) > 0)
                {
                    MessageBox.Show("Xóa thành công!");

                    LoadData();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Không thể xóa!");
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            txtMaChucVu.Clear();
            txtTenChucVu.Clear();
            txtPhuCap.Clear();

            txtTenChucVu.Focus();
        }
    }
}