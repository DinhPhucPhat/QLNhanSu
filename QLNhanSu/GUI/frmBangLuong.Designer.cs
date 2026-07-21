namespace QLNhanSu.GUI
{
    partial class frmBangLuong
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;

        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.Label lblMaLuong;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.Label lblThang;
        private System.Windows.Forms.Label lblNam;
        private System.Windows.Forms.Label lblLuongCoBan;
        private System.Windows.Forms.Label lblPhuCap;
        private System.Windows.Forms.Label lblThuong;
        private System.Windows.Forms.Label lblKhauTru;
        private System.Windows.Forms.Label lblTongLuongTitle;

        private System.Windows.Forms.TextBox txtMaLuong;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.NumericUpDown nudThang;
        private System.Windows.Forms.NumericUpDown nudNam;
        private System.Windows.Forms.TextBox txtLuongCoBan;
        private System.Windows.Forms.TextBox txtPhuCap;
        private System.Windows.Forms.TextBox txtThuong;
        private System.Windows.Forms.TextBox txtKhauTru;
        private System.Windows.Forms.TextBox txtTongLuong;

        private System.Windows.Forms.Panel panelTongLuong;
        private System.Windows.Forms.Label lblTongLuong;

        private System.Windows.Forms.Panel panelButtons;

        private System.Windows.Forms.Button btnTinhLuong;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;

        private System.Windows.Forms.Label lblDanhSach;
        private System.Windows.Forms.DataGridView dgvBangLuong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();

            this.panelInput = new System.Windows.Forms.Panel();

            this.lblMaLuong = new System.Windows.Forms.Label();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.lblThang = new System.Windows.Forms.Label();
            this.lblNam = new System.Windows.Forms.Label();
            this.lblLuongCoBan = new System.Windows.Forms.Label();
            this.lblPhuCap = new System.Windows.Forms.Label();
            this.lblThuong = new System.Windows.Forms.Label();
            this.lblKhauTru = new System.Windows.Forms.Label();
            this.lblTongLuongTitle = new System.Windows.Forms.Label();

            this.txtMaLuong = new System.Windows.Forms.TextBox();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.nudThang = new System.Windows.Forms.NumericUpDown();
            this.nudNam = new System.Windows.Forms.NumericUpDown();

            this.txtLuongCoBan = new System.Windows.Forms.TextBox();
            this.txtPhuCap = new System.Windows.Forms.TextBox();
            this.txtThuong = new System.Windows.Forms.TextBox();
            this.txtKhauTru = new System.Windows.Forms.TextBox();
            this.txtTongLuong = new System.Windows.Forms.TextBox();

            this.panelTongLuong = new System.Windows.Forms.Panel();
            this.lblTongLuong = new System.Windows.Forms.Label();

            this.panelButtons = new System.Windows.Forms.Panel();

            this.btnTinhLuong = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();

            this.lblDanhSach = new System.Windows.Forms.Label();
            this.dgvBangLuong = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.nudThang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBangLuong)).BeginInit();

            this.panelHeader.SuspendLayout();
            this.panelInput.SuspendLayout();
            this.panelTongLuong.SuspendLayout();
            this.panelButtons.SuspendLayout();

            this.SuspendLayout();

            // =====================================================
            // FORM
            // =====================================================

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(9F, 20F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.BackColor =
                System.Drawing.Color.FromArgb(245, 247, 250);

            this.ClientSize =
                new System.Drawing.Size(1200, 850);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.None;

            this.Name =
                "frmBangLuong";

            this.Text =
                "Quản lý bảng lương";

            this.Load +=
                new System.EventHandler(
                    this.frmBangLuong_Load);

            // =====================================================
            // HEADER
            // =====================================================

            this.panelHeader.BackColor =
                System.Drawing.Color.White;

            this.panelHeader.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.panelHeader.Height =
                90;

            this.panelHeader.Controls.Add(
                this.lblSubTitle);

            this.panelHeader.Controls.Add(
                this.lblTitle);

            this.lblTitle.AutoSize = true;

            this.lblTitle.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    22F,
                    System.Drawing.FontStyle.Bold);

            this.lblTitle.ForeColor =
                System.Drawing.Color.FromArgb(
                    30, 64, 175);

            this.lblTitle.Location =
                new System.Drawing.Point(30, 12);

            this.lblTitle.Text =
                "QUẢN LÝ BẢNG LƯƠNG";

            this.lblSubTitle.AutoSize = true;

            this.lblSubTitle.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F);

            this.lblSubTitle.ForeColor =
                System.Drawing.Color.Gray;

            this.lblSubTitle.Location =
                new System.Drawing.Point(34, 55);

            this.lblSubTitle.Text =
                "Quản lý lương, phụ cấp, thưởng và khấu trừ nhân viên";

            // =====================================================
            // PANEL INPUT
            // =====================================================

            this.panelInput.BackColor =
                System.Drawing.Color.White;

            this.panelInput.Location =
                new System.Drawing.Point(25, 110);

            this.panelInput.Size =
                new System.Drawing.Size(1150, 250);

            this.panelInput.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.panelInput.Controls.Add(
                this.lblMaLuong);

            this.panelInput.Controls.Add(
                this.txtMaLuong);

            this.panelInput.Controls.Add(
                this.lblNhanVien);

            this.panelInput.Controls.Add(
                this.cboNhanVien);

            this.panelInput.Controls.Add(
                this.lblThang);

            this.panelInput.Controls.Add(
                this.nudThang);

            this.panelInput.Controls.Add(
                this.lblNam);

            this.panelInput.Controls.Add(
                this.nudNam);

            this.panelInput.Controls.Add(
                this.lblLuongCoBan);

            this.panelInput.Controls.Add(
                this.txtLuongCoBan);

            this.panelInput.Controls.Add(
                this.lblPhuCap);

            this.panelInput.Controls.Add(
                this.txtPhuCap);

            this.panelInput.Controls.Add(
                this.lblThuong);

            this.panelInput.Controls.Add(
                this.txtThuong);

            this.panelInput.Controls.Add(
                this.lblKhauTru);

            this.panelInput.Controls.Add(
                this.txtKhauTru);

            // =====================================================
            // LABELS
            // =====================================================

            this.lblMaLuong.Text =
                "Mã lương";

            this.lblMaLuong.Location =
                new System.Drawing.Point(30, 25);

            this.lblMaLuong.AutoSize = true;

            this.lblNhanVien.Text =
                "Nhân viên";

            this.lblNhanVien.Location =
                new System.Drawing.Point(30, 80);

            this.lblNhanVien.AutoSize = true;

            this.lblThang.Text =
                "Tháng";

            this.lblThang.Location =
                new System.Drawing.Point(30, 135);

            this.lblThang.AutoSize = true;

            this.lblNam.Text =
                "Năm";

            this.lblNam.Location =
                new System.Drawing.Point(30, 190);

            this.lblNam.AutoSize = true;

            this.lblLuongCoBan.Text =
                "Lương cơ bản";

            this.lblLuongCoBan.Location =
                new System.Drawing.Point(430, 25);

            this.lblLuongCoBan.AutoSize = true;

            this.lblPhuCap.Text =
                "Phụ cấp";

            this.lblPhuCap.Location =
                new System.Drawing.Point(430, 80);

            this.lblPhuCap.AutoSize = true;

            this.lblThuong.Text =
                "Thưởng";

            this.lblThuong.Location =
                new System.Drawing.Point(430, 135);

            this.lblThuong.AutoSize = true;

            this.lblKhauTru.Text =
                "Khấu trừ";

            this.lblKhauTru.Location =
                new System.Drawing.Point(430, 190);

            this.lblKhauTru.AutoSize = true;

            // =====================================================
            // TEXTBOX
            // =====================================================

            this.txtMaLuong.Location =
                new System.Drawing.Point(150, 20);

            this.txtMaLuong.Size =
                new System.Drawing.Size(220, 27);

            this.txtMaLuong.ReadOnly = true;

            this.txtMaLuong.BackColor =
                System.Drawing.Color.FromArgb(
                    241, 245, 249);

            this.cboNhanVien.Location =
                new System.Drawing.Point(150, 75);

            this.cboNhanVien.Size =
                new System.Drawing.Size(220, 28);

            this.cboNhanVien.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.nudThang.Location =
                new System.Drawing.Point(150, 130);

            this.nudThang.Size =
                new System.Drawing.Size(100, 27);

            this.nudThang.Minimum =
                1;

            this.nudThang.Maximum =
                12;

            this.nudNam.Location =
                new System.Drawing.Point(150, 185);

            this.nudNam.Size =
                new System.Drawing.Size(100, 27);

            this.nudNam.Minimum =
                2020;

            this.nudNam.Maximum =
                2100;

            this.txtLuongCoBan.Location =
                new System.Drawing.Point(550, 20);

            this.txtLuongCoBan.Size =
                new System.Drawing.Size(220, 27);

            this.txtLuongCoBan.KeyPress +=
                new System.Windows.Forms.KeyPressEventHandler(
                    this.txtSo_KeyPress);

            this.txtPhuCap.Location =
                new System.Drawing.Point(550, 75);

            this.txtPhuCap.Size =
                new System.Drawing.Size(220, 27);

            this.txtPhuCap.KeyPress +=
                new System.Windows.Forms.KeyPressEventHandler(
                    this.txtSo_KeyPress);

            this.txtThuong.Location =
                new System.Drawing.Point(550, 130);

            this.txtThuong.Size =
                new System.Drawing.Size(220, 27);

            this.txtThuong.KeyPress +=
                new System.Windows.Forms.KeyPressEventHandler(
                    this.txtSo_KeyPress);

            this.txtKhauTru.Location =
                new System.Drawing.Point(550, 185);

            this.txtKhauTru.Size =
                new System.Drawing.Size(220, 27);

            this.txtKhauTru.KeyPress +=
                new System.Windows.Forms.KeyPressEventHandler(
                    this.txtSo_KeyPress);

            // =====================================================
            // TỔNG LƯƠNG
            // =====================================================

            this.panelTongLuong.BackColor =
                System.Drawing.Color.FromArgb(
                    30, 64, 175);

            this.panelTongLuong.Location =
                new System.Drawing.Point(820, 20);

            this.panelTongLuong.Size =
                new System.Drawing.Size(300, 190);

            this.panelTongLuong.Controls.Add(
                this.lblTongLuongTitle);

            this.panelTongLuong.Controls.Add(
                this.lblTongLuong);

            this.panelInput.Controls.Add(
                this.panelTongLuong);

            this.lblTongLuongTitle.Text =
                "TỔNG LƯƠNG";

            this.lblTongLuongTitle.ForeColor =
                System.Drawing.Color.White;

            this.lblTongLuongTitle.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    12F,
                    System.Drawing.FontStyle.Bold);

            this.lblTongLuongTitle.Location =
                new System.Drawing.Point(80, 35);

            this.lblTongLuongTitle.AutoSize = true;

            this.lblTongLuong.Text =
                "0 VNĐ";

            this.lblTongLuong.ForeColor =
                System.Drawing.Color.White;

            this.lblTongLuong.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    20F,
                    System.Drawing.FontStyle.Bold);

            this.lblTongLuong.Location =
                new System.Drawing.Point(50, 90);

            this.lblTongLuong.AutoSize = true;

            // =====================================================
            // BUTTON PANEL
            // =====================================================

            this.panelButtons.Location =
                new System.Drawing.Point(25, 375);

            this.panelButtons.Size =
                new System.Drawing.Size(1150, 60);

            this.panelButtons.BackColor =
                System.Drawing.Color.Transparent;

            this.panelButtons.Controls.Add(
                this.btnTinhLuong);

            this.panelButtons.Controls.Add(
                this.btnThem);

            this.panelButtons.Controls.Add(
                this.btnSua);

            this.panelButtons.Controls.Add(
                this.btnXoa);

            this.panelButtons.Controls.Add(
                this.btnLamMoi);

            // =====================================================
            // BUTTON
            // =====================================================

            this.btnTinhLuong.Text =
                "TÍNH LƯƠNG";

            this.btnTinhLuong.Location =
                new System.Drawing.Point(0, 5);

            this.btnTinhLuong.Size =
                new System.Drawing.Size(150, 45);

            this.btnTinhLuong.BackColor =
                System.Drawing.Color.FromArgb(
                    16, 185, 129);

            this.btnTinhLuong.ForeColor =
                System.Drawing.Color.White;

            this.btnTinhLuong.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnTinhLuong.FlatAppearance.BorderSize =
                0;

            this.btnTinhLuong.Click +=
                new System.EventHandler(
                    this.btnTinhLuong_Click);

            this.btnThem.Text =
                "THÊM";

            this.btnThem.Location =
                new System.Drawing.Point(170, 5);

            this.btnThem.Size =
                new System.Drawing.Size(120, 45);

            this.btnThem.BackColor =
                System.Drawing.Color.FromArgb(
                    37, 99, 235);

            this.btnThem.ForeColor =
                System.Drawing.Color.White;

            this.btnThem.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnThem.FlatAppearance.BorderSize =
                0;

            this.btnThem.Click +=
                new System.EventHandler(
                    this.btnThem_Click);

            this.btnSua.Text =
                "SỬA";

            this.btnSua.Location =
                new System.Drawing.Point(310, 5);

            this.btnSua.Size =
                new System.Drawing.Size(120, 45);

            this.btnSua.BackColor =
                System.Drawing.Color.FromArgb(
                    245, 158, 11);

            this.btnSua.ForeColor =
                System.Drawing.Color.White;

            this.btnSua.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnSua.FlatAppearance.BorderSize =
                0;

            this.btnSua.Click +=
                new System.EventHandler(
                    this.btnSua_Click);

            this.btnXoa.Text =
                "XÓA";

            this.btnXoa.Location =
                new System.Drawing.Point(450, 5);

            this.btnXoa.Size =
                new System.Drawing.Size(120, 45);

            this.btnXoa.BackColor =
                System.Drawing.Color.FromArgb(
                    220, 38, 38);

            this.btnXoa.ForeColor =
                System.Drawing.Color.White;

            this.btnXoa.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnXoa.FlatAppearance.BorderSize =
                0;

            this.btnXoa.Click +=
                new System.EventHandler(
                    this.btnXoa_Click);

            this.btnLamMoi.Text =
                "LÀM MỚI";

            this.btnLamMoi.Location =
                new System.Drawing.Point(590, 5);

            this.btnLamMoi.Size =
                new System.Drawing.Size(120, 45);

            this.btnLamMoi.BackColor =
                System.Drawing.Color.FromArgb(
                    100, 116, 139);

            this.btnLamMoi.ForeColor =
                System.Drawing.Color.White;

            this.btnLamMoi.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnLamMoi.FlatAppearance.BorderSize =
                0;

            this.btnLamMoi.Click +=
                new System.EventHandler(
                    this.btnLamMoi_Click);

            // =====================================================
            // LABEL DANH SÁCH
            // =====================================================

            this.lblDanhSach.Text =
                "DANH SÁCH BẢNG LƯƠNG";

            this.lblDanhSach.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    13F,
                    System.Drawing.FontStyle.Bold);

            this.lblDanhSach.ForeColor =
                System.Drawing.Color.FromArgb(
                    30, 41, 59);

            this.lblDanhSach.Location =
                new System.Drawing.Point(25, 450);

            this.lblDanhSach.AutoSize = true;

            // =====================================================
            // DATAGRIDVIEW
            // =====================================================

            this.dgvBangLuong.Location =
                new System.Drawing.Point(25, 490);

            this.dgvBangLuong.Size =
                new System.Drawing.Size(
                    1150,
                    330);

            this.dgvBangLuong.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.dgvBangLuong.BackgroundColor =
                System.Drawing.Color.White;

            this.dgvBangLuong.BorderStyle =
                System.Windows.Forms.BorderStyle.None;

            this.dgvBangLuong.AllowUserToAddRows =
                false;

            this.dgvBangLuong.AllowUserToDeleteRows =
                false;

            this.dgvBangLuong.ReadOnly =
                true;

            this.dgvBangLuong.MultiSelect =
                false;

            this.dgvBangLuong.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.dgvBangLuong.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvBangLuong.RowHeadersVisible =
                false;

            this.dgvBangLuong.RowTemplate.Height =
                35;

            this.dgvBangLuong.CellClick +=
                new System.Windows.Forms.DataGridViewCellEventHandler(
                    this.dgvBangLuong_CellClick);

            // =====================================================
            // ADD CONTROLS
            // =====================================================

            this.Controls.Add(
                this.dgvBangLuong);

            this.Controls.Add(
                this.lblDanhSach);

            this.Controls.Add(
                this.panelButtons);

            this.Controls.Add(
                this.panelInput);

            this.Controls.Add(
                this.panelHeader);

            // =====================================================

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();

            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();

            this.panelTongLuong.ResumeLayout(false);
            this.panelTongLuong.PerformLayout();

            this.panelButtons.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.nudThang)).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                (this.nudNam)).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvBangLuong)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}