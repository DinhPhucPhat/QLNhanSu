using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLNhanSu.GUI
{
    partial class frmPhongBan
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelHeader;
        private Panel panelForm;
        private Panel panelTable;

        private Label lblTitle;
        private Label lblSubTitle;

        private Label lblMaPhong;
        private Label lblTenPhong;
        private Label lblMoTa;

        private TextBox txtMaPhong;
        private TextBox txtTenPhong;
        private TextBox txtMoTa;

        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;

        private DataGridView dgvPhongBan;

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
            this.components = new System.ComponentModel.Container();

            // ==============================
            // FORM
            // ==============================

            this.panelHeader = new Panel();
            this.panelForm = new Panel();
            this.panelTable = new Panel();

            this.lblTitle = new Label();
            this.lblSubTitle = new Label();

            this.lblMaPhong = new Label();
            this.lblTenPhong = new Label();
            this.lblMoTa = new Label();

            this.txtMaPhong = new TextBox();
            this.txtTenPhong = new TextBox();
            this.txtMoTa = new TextBox();

            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();

            this.dgvPhongBan = new DataGridView();

            // ==============================
            // PANEL HEADER
            // ==============================

            this.panelHeader.BackColor =
                Color.FromArgb(37, 99, 235);

            this.panelHeader.Dock =
                DockStyle.Top;

            this.panelHeader.Height = 90;

            this.panelHeader.Controls.Add(
                this.lblTitle
            );

            this.panelHeader.Controls.Add(
                this.lblSubTitle
            );

            // ==============================
            // TITLE
            // ==============================

            this.lblTitle.AutoSize = true;

            this.lblTitle.Font =
                new Font(
                    "Segoe UI",
                    22F,
                    FontStyle.Bold
                );

            this.lblTitle.ForeColor =
                Color.White;

            this.lblTitle.Location =
                new Point(30, 12);

            this.lblTitle.Text =
                "QUẢN LÝ PHÒNG BAN";

            // ==============================
            // SUBTITLE
            // ==============================

            this.lblSubTitle.AutoSize = true;

            this.lblSubTitle.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Regular
                );

            this.lblSubTitle.ForeColor =
                Color.FromArgb(
                    219,
                    234,
                    254
                );

            this.lblSubTitle.Location =
                new Point(33, 53);

            this.lblSubTitle.Text =
                "Quản lý danh sách phòng ban trong hệ thống";

            // ==============================
            // PANEL FORM
            // ==============================

            this.panelForm.Dock =
                DockStyle.Top;

            this.panelForm.Height =
                230;

            this.panelForm.BackColor =
                Color.White;

            // ==============================
            // LABEL MÃ PHÒNG
            // ==============================

            this.lblMaPhong.AutoSize = true;

            this.lblMaPhong.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold
                );

            this.lblMaPhong.Location =
                new Point(40, 25);

            this.lblMaPhong.Text =
                "Mã phòng";

            // ==============================
            // TEXT MÃ PHÒNG
            // ==============================

            this.txtMaPhong.Location =
                new Point(40, 55);

            this.txtMaPhong.Size =
                new Size(250, 30);

            this.txtMaPhong.ReadOnly =
                true;

            this.txtMaPhong.BackColor =
                Color.FromArgb(
                    243,
                    244,
                    246
                );

            // ==============================
            // LABEL TÊN PHÒNG
            // ==============================

            this.lblTenPhong.AutoSize = true;

            this.lblTenPhong.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold
                );

            this.lblTenPhong.Location =
                new Point(330, 25);

            this.lblTenPhong.Text =
                "Tên phòng *";

            // ==============================
            // TEXT TÊN PHÒNG
            // ==============================

            this.txtTenPhong.Location =
                new Point(330, 55);

            this.txtTenPhong.Size =
                new Size(250, 30);

            // ==============================
            // LABEL MÔ TẢ
            // ==============================

            this.lblMoTa.AutoSize = true;

            this.lblMoTa.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold
                );

            this.lblMoTa.Location =
                new Point(620, 25);

            this.lblMoTa.Text =
                "Mô tả";

            // ==============================
            // TEXT MÔ TẢ
            // ==============================

            this.txtMoTa.Location =
                new Point(620, 55);

            this.txtMoTa.Size =
                new Size(300, 70);

            this.txtMoTa.Multiline =
                true;

            this.txtMoTa.ScrollBars =
                ScrollBars.Vertical;

            // ==============================
            // BUTTON THÊM
            // ==============================

            this.btnThem.Location =
                new Point(40, 145);

            this.btnThem.Size =
                new Size(120, 42);

            this.btnThem.Text =
                "＋  Thêm";

            this.btnThem.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold
                );

            this.btnThem.BackColor =
                Color.FromArgb(
                    22,
                    163,
                    74
                );

            this.btnThem.ForeColor =
                Color.White;

            this.btnThem.FlatStyle =
                FlatStyle.Flat;

            this.btnThem.FlatAppearance.BorderSize =
                0;

            // ==============================
            // BUTTON SỬA
            // ==============================

            this.btnSua.Location =
                new Point(175, 145);

            this.btnSua.Size =
                new Size(120, 42);

            this.btnSua.Text =
                "✎  Sửa";

            this.btnSua.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold
                );

            this.btnSua.BackColor =
                Color.FromArgb(
                    37,
                    99,
                    235
                );

            this.btnSua.ForeColor =
                Color.White;

            this.btnSua.FlatStyle =
                FlatStyle.Flat;

            this.btnSua.FlatAppearance.BorderSize =
                0;

            // ==============================
            // BUTTON XÓA
            // ==============================

            this.btnXoa.Location =
                new Point(310, 145);

            this.btnXoa.Size =
                new Size(120, 42);

            this.btnXoa.Text =
                "✖  Xóa";

            this.btnXoa.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold
                );

            this.btnXoa.BackColor =
                Color.FromArgb(
                    220,
                    38,
                    38
                );

            this.btnXoa.ForeColor =
                Color.White;

            this.btnXoa.FlatStyle =
                FlatStyle.Flat;

            this.btnXoa.FlatAppearance.BorderSize =
                0;

            // ==============================
            // BUTTON LÀM MỚI
            // ==============================

            this.btnLamMoi.Location =
                new Point(445, 145);

            this.btnLamMoi.Size =
                new Size(120, 42);

            this.btnLamMoi.Text =
                "↻  Làm mới";

            this.btnLamMoi.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold
                );

            this.btnLamMoi.BackColor =
                Color.FromArgb(
                    107,
                    114,
                    128
                );

            this.btnLamMoi.ForeColor =
                Color.White;

            this.btnLamMoi.FlatStyle =
                FlatStyle.Flat;

            this.btnLamMoi.FlatAppearance.BorderSize =
                0;

            // ==============================
            // PANEL TABLE
            // ==============================

            this.panelTable.Dock =
                DockStyle.Fill;

            this.panelTable.Padding =
                new Padding(
                    30,
                    10,
                    30,
                    30
                );

            this.panelTable.BackColor =
                Color.FromArgb(
                    243,
                    244,
                    246
                );

            // ==============================
            // DATAGRIDVIEW
            // ==============================

            this.dgvPhongBan.Dock =
                DockStyle.Fill;

            this.dgvPhongBan.BackgroundColor =
                Color.White;

            this.dgvPhongBan.BorderStyle =
                BorderStyle.None;

            this.dgvPhongBan.AllowUserToAddRows =
                false;

            this.dgvPhongBan.AllowUserToDeleteRows =
                false;

            this.dgvPhongBan.ReadOnly =
                true;

            this.dgvPhongBan.MultiSelect =
                false;

            this.dgvPhongBan.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvPhongBan.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvPhongBan.RowHeadersVisible =
                false;

            this.dgvPhongBan.RowTemplate.Height =
                38;

            this.dgvPhongBan.EnableHeadersVisualStyles =
                false;

            this.dgvPhongBan.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor =
                        Color.FromArgb(
                            37,
                            99,
                            235
                        ),

                    ForeColor =
                        Color.White,

                    Font =
                        new Font(
                            "Segoe UI",
                            10F,
                            FontStyle.Bold
                        ),

                    Alignment =
                        DataGridViewContentAlignment.MiddleCenter
                };

            this.dgvPhongBan.DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Font =
                        new Font(
                            "Segoe UI",
                            10F
                        ),

                    SelectionBackColor =
                        Color.FromArgb(
                            219,
                            234,
                            254
                        ),

                    SelectionForeColor =
                        Color.Black
                };

            // ==============================
            // ADD CONTROLS
            // ==============================

            this.panelForm.Controls.Add(
                this.lblMaPhong
            );

            this.panelForm.Controls.Add(
                this.txtMaPhong
            );

            this.panelForm.Controls.Add(
                this.lblTenPhong
            );

            this.panelForm.Controls.Add(
                this.txtTenPhong
            );

            this.panelForm.Controls.Add(
                this.lblMoTa
            );

            this.panelForm.Controls.Add(
                this.txtMoTa
            );

            this.panelForm.Controls.Add(
                this.btnThem
            );

            this.panelForm.Controls.Add(
                this.btnSua
            );

            this.panelForm.Controls.Add(
                this.btnXoa
            );

            this.panelForm.Controls.Add(
                this.btnLamMoi
            );

            this.panelTable.Controls.Add(
                this.dgvPhongBan
            );

            // ==============================
            // FORM
            // ==============================

            this.AutoScaleDimensions =
                new SizeF(
                    96F,
                    96F
                );

            this.AutoScaleMode =
                AutoScaleMode.Dpi;

            this.BackColor =
                Color.FromArgb(
                    243,
                    244,
                    246
                );

            this.ClientSize =
                new Size(
                    1000,
                    650
                );

            this.Controls.Add(
                this.panelTable
            );

            this.Controls.Add(
                this.panelForm
            );

            this.Controls.Add(
                this.panelHeader
            );

            this.FormBorderStyle =
                FormBorderStyle.None;

            this.Name =
                "frmPhongBan";

            this.Text =
                "Quản lý phòng ban";

            this.StartPosition =
                FormStartPosition.CenterScreen;
        }
    }
}