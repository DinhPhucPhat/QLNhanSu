namespace QLNhanSu.GUI
{
    partial class frmChucVu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();

            this.groupBoxThongTin = new System.Windows.Forms.GroupBox();

            this.label1 = new System.Windows.Forms.Label();
            this.txtMaChucVu = new System.Windows.Forms.MaskedTextBox();

            this.label3 = new System.Windows.Forms.Label();
            this.txtTenChucVu = new System.Windows.Forms.TextBox();

            this.label4 = new System.Windows.Forms.Label();
            this.txtPhuCap = new System.Windows.Forms.TextBox();

            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();

            this.lblDanhSach = new System.Windows.Forms.Label();
            this.dgvChucVu = new System.Windows.Forms.DataGridView();

            this.groupBoxThongTin.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dgvChucVu)).BeginInit();

            this.SuspendLayout();

            // =====================================================
            // FORM
            // =====================================================

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(8F, 20F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.BackColor =
                System.Drawing.Color.FromArgb(241, 245, 249);

            this.ClientSize =
                new System.Drawing.Size(1100, 700);

            this.Controls.Add(this.dgvChucVu);
            this.Controls.Add(this.lblDanhSach);
            this.Controls.Add(this.groupBoxThongTin);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblTitle);

            this.Name =
                "frmChucVu";

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text =
                "Quản lý chức vụ";

            this.Load +=
                new System.EventHandler(this.frmChucVu_Load);

            // =====================================================
            // TITLE
            // =====================================================

            this.lblTitle.AutoSize = true;

            this.lblTitle.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    20F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0))
                );

            this.lblTitle.ForeColor =
                System.Drawing.Color.FromArgb(15, 23, 42);

            this.lblTitle.Location =
                new System.Drawing.Point(30, 20);

            this.lblTitle.Name =
                "lblTitle";

            this.lblTitle.Text =
                "QUẢN LÝ CHỨC VỤ";

            // =====================================================
            // DESCRIPTION
            // =====================================================

            this.lblDescription.AutoSize = true;

            this.lblDescription.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0))
                );

            this.lblDescription.ForeColor =
                System.Drawing.Color.FromArgb(100, 116, 139);

            this.lblDescription.Location =
                new System.Drawing.Point(34, 58);

            this.lblDescription.Name =
                "lblDescription";

            this.lblDescription.Text =
                "Quản lý danh sách chức vụ và mức phụ cấp của từng vị trí";

            // =====================================================
            // GROUPBOX THÔNG TIN
            // =====================================================

            this.groupBoxThongTin.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left) |
                System.Windows.Forms.AnchorStyles.Right)));

            this.groupBoxThongTin.BackColor =
                System.Drawing.Color.White;

            this.groupBoxThongTin.Controls.Add(
                this.label1
            );

            this.groupBoxThongTin.Controls.Add(
                this.txtMaChucVu
            );

            this.groupBoxThongTin.Controls.Add(
                this.label3
            );

            this.groupBoxThongTin.Controls.Add(
                this.txtTenChucVu
            );

            this.groupBoxThongTin.Controls.Add(
                this.label4
            );

            this.groupBoxThongTin.Controls.Add(
                this.txtPhuCap
            );

            this.groupBoxThongTin.Controls.Add(
                this.btnThem
            );

            this.groupBoxThongTin.Controls.Add(
                this.btnSua
            );

            this.groupBoxThongTin.Controls.Add(
                this.btnXoa
            );

            this.groupBoxThongTin.Controls.Add(
                this.btnLamMoi
            );

            this.groupBoxThongTin.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0))
                );

            this.groupBoxThongTin.ForeColor =
                System.Drawing.Color.FromArgb(30, 41, 59);

            this.groupBoxThongTin.Location =
                new System.Drawing.Point(30, 90);

            this.groupBoxThongTin.Name =
                "groupBoxThongTin";

            this.groupBoxThongTin.Size =
                new System.Drawing.Size(1040, 270);

            this.groupBoxThongTin.TabIndex =
                1;

            this.groupBoxThongTin.TabStop =
                false;

            this.groupBoxThongTin.Text =
                "THÔNG TIN CHỨC VỤ";

            // =====================================================
            // LABEL MÃ CHỨC VỤ
            // =====================================================

            this.label1.AutoSize = true;

            this.label1.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0))
                );

            this.label1.ForeColor =
                System.Drawing.Color.FromArgb(51, 65, 85);

            this.label1.Location =
                new System.Drawing.Point(40, 55);

            this.label1.Name =
                "label1";

            this.label1.Text =
                "Mã chức vụ";

            // =====================================================
            // TEXT MÃ CHỨC VỤ
            // =====================================================

            this.txtMaChucVu.BackColor =
                System.Drawing.Color.FromArgb(226, 232, 240);

            this.txtMaChucVu.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtMaChucVu.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0))
                );

            this.txtMaChucVu.Location =
                new System.Drawing.Point(170, 51);

            this.txtMaChucVu.Name =
                "txtMaChucVu";

            this.txtMaChucVu.ReadOnly =
                true;

            this.txtMaChucVu.Size =
                new System.Drawing.Size(250, 25);

            this.txtMaChucVu.TabIndex =
                1;

            // =====================================================
            // LABEL TÊN CHỨC VỤ
            // =====================================================

            this.label3.AutoSize = true;

            this.label3.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0))
                );

            this.label3.ForeColor =
                System.Drawing.Color.FromArgb(51, 65, 85);

            this.label3.Location =
                new System.Drawing.Point(40, 105);

            this.label3.Name =
                "label3";

            this.label3.Text =
                "Tên chức vụ";

            // =====================================================
            // TEXT TÊN CHỨC VỤ
            // =====================================================

            this.txtTenChucVu.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtTenChucVu.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0))
                );

            this.txtTenChucVu.Location =
                new System.Drawing.Point(170, 101);

            this.txtTenChucVu.Name =
                "txtTenChucVu";

            this.txtTenChucVu.Size =
                new System.Drawing.Size(250, 25);

            this.txtTenChucVu.TabIndex =
                2;

            // =====================================================
            // LABEL PHỤ CẤP
            // =====================================================

            this.label4.AutoSize = true;

            this.label4.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0))
                );

            this.label4.ForeColor =
                System.Drawing.Color.FromArgb(51, 65, 85);

            this.label4.Location =
                new System.Drawing.Point(40, 155);

            this.label4.Name =
                "label4";

            this.label4.Text =
                "Phụ cấp";

            // =====================================================
            // TEXT PHỤ CẤP
            // =====================================================

            this.txtPhuCap.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtPhuCap.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0))
                );

            this.txtPhuCap.Location =
                new System.Drawing.Point(170, 151);

            this.txtPhuCap.Name =
                "txtPhuCap";

            this.txtPhuCap.Size =
                new System.Drawing.Size(250, 25);

            this.txtPhuCap.TabIndex =
                3;

            // =====================================================
            // BUTTON THÊM
            // =====================================================

            this.btnThem.BackColor =
                System.Drawing.Color.FromArgb(22, 163, 74);

            this.btnThem.FlatAppearance.BorderSize =
                0;

            this.btnThem.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnThem.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.btnThem.ForeColor =
                System.Drawing.Color.White;

            this.btnThem.Location =
                new System.Drawing.Point(480, 50);

            this.btnThem.Name =
                "btnThem";

            this.btnThem.Size =
                new System.Drawing.Size(125, 42);

            this.btnThem.TabIndex =
                4;

            this.btnThem.Text =
                "＋  Thêm";

            this.btnThem.UseVisualStyleBackColor =
                false;

            this.btnThem.Click +=
                new System.EventHandler(this.btnThem_Click);

            // =====================================================
            // BUTTON SỬA
            // =====================================================

            this.btnSua.BackColor =
                System.Drawing.Color.FromArgb(37, 99, 235);

            this.btnSua.FlatAppearance.BorderSize =
                0;

            this.btnSua.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnSua.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.btnSua.ForeColor =
                System.Drawing.Color.White;

            this.btnSua.Location =
                new System.Drawing.Point(625, 50);

            this.btnSua.Name =
                "btnSua";

            this.btnSua.Size =
                new System.Drawing.Size(125, 42);

            this.btnSua.TabIndex =
                5;

            this.btnSua.Text =
                "✎  Sửa";

            this.btnSua.UseVisualStyleBackColor =
                false;

            this.btnSua.Click +=
                new System.EventHandler(this.btnSua_Click);

            // =====================================================
            // BUTTON XÓA
            // =====================================================

            this.btnXoa.BackColor =
                System.Drawing.Color.FromArgb(220, 38, 38);

            this.btnXoa.FlatAppearance.BorderSize =
                0;

            this.btnXoa.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnXoa.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.btnXoa.ForeColor =
                System.Drawing.Color.White;

            this.btnXoa.Location =
                new System.Drawing.Point(770, 50);

            this.btnXoa.Name =
                "btnXoa";

            this.btnXoa.Size =
                new System.Drawing.Size(125, 42);

            this.btnXoa.TabIndex =
                6;

            this.btnXoa.Text =
                "✕  Xóa";

            this.btnXoa.UseVisualStyleBackColor =
                false;

            this.btnXoa.Click +=
                new System.EventHandler(this.btnXoa_Click);

            // =====================================================
            // BUTTON LÀM MỚI
            // =====================================================

            this.btnLamMoi.BackColor =
                System.Drawing.Color.FromArgb(100, 116, 139);

            this.btnLamMoi.FlatAppearance.BorderSize =
                0;

            this.btnLamMoi.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnLamMoi.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.btnLamMoi.ForeColor =
                System.Drawing.Color.White;

            this.btnLamMoi.Location =
                new System.Drawing.Point(480, 110);

            this.btnLamMoi.Name =
                "btnLamMoi";

            this.btnLamMoi.Size =
                new System.Drawing.Size(125, 42);

            this.btnLamMoi.TabIndex =
                7;

            this.btnLamMoi.Text =
                "↻  Làm mới";

            this.btnLamMoi.UseVisualStyleBackColor =
                false;

            this.btnLamMoi.Click +=
                new System.EventHandler(this.btnLamMoi_Click);

            // =====================================================
            // LABEL DANH SÁCH
            // =====================================================

            this.lblDanhSach.AutoSize =
                true;

            this.lblDanhSach.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    12F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblDanhSach.ForeColor =
                System.Drawing.Color.FromArgb(15, 23, 42);

            this.lblDanhSach.Location =
                new System.Drawing.Point(30, 370);

            this.lblDanhSach.Name =
                "lblDanhSach";

            this.lblDanhSach.Text =
                "DANH SÁCH CHỨC VỤ";

            // =====================================================
            // DATAGRIDVIEW
            // =====================================================

            this.dgvChucVu.AllowUserToAddRows =
                false;

            this.dgvChucVu.AllowUserToDeleteRows =
                false;

            this.dgvChucVu.AllowUserToResizeRows =
                false;

            this.dgvChucVu.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom) |
                System.Windows.Forms.AnchorStyles.Left) |
                System.Windows.Forms.AnchorStyles.Right)));

            this.dgvChucVu.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvChucVu.BackgroundColor =
                System.Drawing.Color.White;

            this.dgvChucVu.BorderStyle =
                System.Windows.Forms.BorderStyle.None;

            this.dgvChucVu.CellBorderStyle =
                System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;

            this.dgvChucVu.ColumnHeadersBorderStyle =
                System.Windows.Forms.DataGridViewHeaderBorderStyle.None;

            this.dgvChucVu.ColumnHeadersDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(30, 41, 59);

            this.dgvChucVu.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.dgvChucVu.ColumnHeadersDefaultCellStyle.ForeColor =
                System.Drawing.Color.White;

            this.dgvChucVu.ColumnHeadersHeight =
                42;

            this.dgvChucVu.EnableHeadersVisualStyles =
                false;

            this.dgvChucVu.DefaultCellStyle.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F
                );

            this.dgvChucVu.DefaultCellStyle.SelectionBackColor =
                System.Drawing.Color.FromArgb(219, 234, 254);

            this.dgvChucVu.DefaultCellStyle.SelectionForeColor =
                System.Drawing.Color.FromArgb(15, 23, 42);

            this.dgvChucVu.Location =
                new System.Drawing.Point(30, 405);

            this.dgvChucVu.MultiSelect =
                false;

            this.dgvChucVu.Name =
                "dgvChucVu";

            this.dgvChucVu.ReadOnly =
                true;

            this.dgvChucVu.RowHeadersVisible =
                false;

            this.dgvChucVu.RowTemplate.Height =
                38;

            this.dgvChucVu.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.dgvChucVu.Size =
                new System.Drawing.Size(1040, 260);

            this.dgvChucVu.TabIndex =
                8;

            this.dgvChucVu.CellClick +=
                new System.Windows.Forms.DataGridViewCellEventHandler(
                    this.dgvChucVu_CellClick
                );

            // =====================================================
            // END
            // =====================================================

            this.groupBoxThongTin.ResumeLayout(false);
            this.groupBoxThongTin.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvChucVu)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;

        private System.Windows.Forms.MaskedTextBox txtMaChucVu;
        private System.Windows.Forms.TextBox txtTenChucVu;
        private System.Windows.Forms.TextBox txtPhuCap;

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;

        private System.Windows.Forms.DataGridView dgvChucVu;

        private System.Windows.Forms.GroupBox groupBoxThongTin;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblDanhSach;
    }
}