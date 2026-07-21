using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QLNhanSu.Common;

namespace QLNhanSu.GUI
{
    public partial class frmDashboard : Form
    {
        // =====================================================
        // DATABASE
        // =====================================================

        private readonly string connectionString =
            @"Server=.\SQLEXPRESS;Database=QLNhanSu;Trusted_Connection=True;TrustServerCertificate=True;";

        // =====================================================
        // MAIN CONTROL
        // =====================================================

        private Panel mainPanel;

        // =====================================================
        // STATISTICS
        // =====================================================

        private Label lblNhanVien;
        private Label lblPhongBan;
        private Label lblChucVu;
        private Label lblTaiKhoan;

        private Label lblUserName;

        // =====================================================
        // COLORS
        // =====================================================

        private Color BackgroundColor =
            Color.FromArgb(245, 247, 250);

        private Color TextColor =
            Color.FromArgb(31, 41, 55);

        private Color SubTextColor =
            Color.FromArgb(107, 114, 128);

        private Color BlueColor =
            Color.FromArgb(37, 99, 235);

        private Color GreenColor =
            Color.FromArgb(16, 185, 129);

        private Color OrangeColor =
            Color.FromArgb(245, 158, 11);

        private Color PurpleColor =
            Color.FromArgb(139, 92, 246);

        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public frmDashboard()
        {
            InitializeComponent();

            BuildDashboard();

            LoadDashboardData();
        }

        // =====================================================
        // BUILD DASHBOARD
        // =====================================================

        private void BuildDashboard()
        {
            this.BackColor = BackgroundColor;

            // Main Panel
            mainPanel = new Panel();

            mainPanel.Dock =
                DockStyle.Fill;

            mainPanel.BackColor =
                BackgroundColor;

            this.Controls.Add(mainPanel);

            // =================================================
            // HEADER
            // =================================================

            Panel header =
                CreateHeader();

            header.Dock =
                DockStyle.Top;

            mainPanel.Controls.Add(header);

            // =================================================
            // STATISTICS CARDS
            // =================================================

            FlowLayoutPanel cardsPanel =
                new FlowLayoutPanel();

            cardsPanel.Dock =
                DockStyle.Top;

            cardsPanel.Height =
                150;

            cardsPanel.Padding =
                new Padding(
                    30,
                    15,
                    30,
                    10
                );

            cardsPanel.BackColor =
                BackgroundColor;

            cardsPanel.WrapContents =
                false;

            cardsPanel.AutoScroll =
                true;

            // Card 1
            Panel card1 =
                CreateStatisticsCard(
                    "NHÂN VIÊN",
                    "👥",
                    BlueColor,
                    out lblNhanVien
                );

            // Card 2
            Panel card2 =
                CreateStatisticsCard(
                    "PHÒNG BAN",
                    "🏢",
                    GreenColor,
                    out lblPhongBan
                );

            // Card 3
            Panel card3 =
                CreateStatisticsCard(
                    "CHỨC VỤ",
                    "💼",
                    OrangeColor,
                    out lblChucVu
                );

            // Card 4
            Panel card4 =
                CreateStatisticsCard(
                    "TÀI KHOẢN",
                    "🔐",
                    PurpleColor,
                    out lblTaiKhoan
                );

            cardsPanel.Controls.Add(card1);
            cardsPanel.Controls.Add(card2);
            cardsPanel.Controls.Add(card3);
            cardsPanel.Controls.Add(card4);

            mainPanel.Controls.Add(cardsPanel);

            // =================================================
            // CONTENT
            // =================================================

            TableLayoutPanel content =
                new TableLayoutPanel();

            content.Dock =
                DockStyle.Fill;

            content.BackColor =
                BackgroundColor;

            content.Padding =
                new Padding(
                    30,
                    15,
                    30,
                    30
                );

            content.ColumnCount =
                2;

            content.RowCount =
                2;

            content.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    65
                )
            );

            content.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    35
                )
            );

            content.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    65
                )
            );

            content.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    35
                )
            );

            // =================================================
            // STATISTICS
            // =================================================

            Panel statistics =
                CreateStatisticsPanel();

            content.Controls.Add(
                statistics,
                0,
                0
            );

            // =================================================
            // QUICK ACTION
            // =================================================

            Panel quickActions =
                CreateQuickActionsPanel();

            content.Controls.Add(
                quickActions,
                1,
                0
            );

            // =================================================
            // RECENT ACTIVITY
            // =================================================

            Panel activity =
                CreateRecentActivityPanel();

            content.Controls.Add(
                activity,
                0,
                1
            );

            // =================================================
            // SYSTEM STATUS
            // =================================================

            Panel status =
                CreateSystemStatusPanel();

            content.Controls.Add(
                status,
                1,
                1
            );

            mainPanel.Controls.Add(content);
        }

        // =====================================================
        // HEADER
        // =====================================================

        private Panel CreateHeader()
        {
            Panel header =
                new Panel();

            header.Height =
                90;

            header.BackColor =
                Color.White;

            Label title =
                new Label();

            title.Text =
                "DASHBOARD";

            title.Font =
                new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold
                );

            title.ForeColor =
                TextColor;

            title.AutoSize =
                true;

            title.Location =
                new Point(
                    30,
                    18
                );

            Label subtitle =
                new Label();

            subtitle.Text =
                "Tổng quan hệ thống quản lý nhân sự";

            subtitle.Font =
                new Font(
                    "Segoe UI",
                    10
                );

            subtitle.ForeColor =
                SubTextColor;

            subtitle.AutoSize =
                true;

            subtitle.Location =
                new Point(
                    33,
                    55
                );

            lblUserName =
                new Label();

            string username =
                "Admin";

            try
            {
                if (CurrentUser.TenDangNhap != null)
                    username =
                        CurrentUser.TenDangNhap;
            }
            catch
            {
                username =
                    "Admin";
            }

            lblUserName.Text =
                "Xin chào, " +
                username +
                " 👋";

            lblUserName.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold
                );

            lblUserName.ForeColor =
                BlueColor;

            lblUserName.AutoSize =
                true;

            lblUserName.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;

            header.Resize +=
                (s, e) =>
                {
                    lblUserName.Location =
                        new Point(
                            header.Width -
                            lblUserName.Width -
                            35,
                            32
                        );
                };

            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            header.Controls.Add(lblUserName);

            return header;
        }

        // =====================================================
        // STATISTICS CARD
        // =====================================================

        private Panel CreateStatisticsCard(
            string title,
            string icon,
            Color color,
            out Label numberLabel)
        {
            Panel card =
                new Panel();

            card.Width =
                245;

            card.Height =
                115;

            card.BackColor =
                Color.White;

            card.Margin =
                new Padding(
                    8,
                    5,
                    8,
                    5
                );

            // Thanh màu
            Panel colorBar =
                new Panel();

            colorBar.Width =
                6;

            colorBar.Dock =
                DockStyle.Left;

            colorBar.BackColor =
                color;

            // Icon
            Label iconLabel =
                new Label();

            iconLabel.Text =
                icon;

            iconLabel.Font =
                new Font(
                    "Segoe UI Emoji",
                    20
                );

            iconLabel.AutoSize =
                true;

            iconLabel.Location =
                new Point(
                    25,
                    20
                );

            // Title
            Label titleLabel =
                new Label();

            titleLabel.Text =
                title;

            titleLabel.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold
                );

            titleLabel.ForeColor =
                SubTextColor;

            titleLabel.AutoSize =
                true;

            titleLabel.Location =
                new Point(
                    75,
                    20
                );

            // Number
            numberLabel =
                new Label();

            numberLabel.Text =
                "0";

            numberLabel.Font =
                new Font(
                    "Segoe UI",
                    26,
                    FontStyle.Bold
                );

            numberLabel.ForeColor =
                color;

            numberLabel.AutoSize =
                true;

            numberLabel.Location =
                new Point(
                    75,
                    48
                );

            card.Controls.Add(colorBar);
            card.Controls.Add(iconLabel);
            card.Controls.Add(titleLabel);
            card.Controls.Add(numberLabel);

            return card;
        }

        // =====================================================
        // STATISTICS PANEL
        // =====================================================

        private Panel CreateStatisticsPanel()
        {
            Panel panel =
                CreateWhitePanel();

            Label title =
                CreateSectionTitle(
                    "📊  THỐNG KÊ NHÂN SỰ"
                );

            title.Location =
                new Point(
                    20,
                    20
                );

            panel.Controls.Add(title);

            Label info =
                new Label();

            info.Text =
                "Dữ liệu tổng quan nhân sự";

            info.Font =
                new Font(
                    "Segoe UI",
                    10
                );

            info.ForeColor =
                SubTextColor;

            info.AutoSize =
                true;

            info.Location =
                new Point(
                    20,
                    55
                );

            panel.Controls.Add(info);

            // Nam
            Label male =
                new Label();

            male.Text =
                "Nam";

            male.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold
                );

            male.Location =
                new Point(
                    30,
                    100
                );

            male.AutoSize =
                true;

            // Thanh Nam
            Panel maleBar =
                new Panel();

            maleBar.BackColor =
                BlueColor;

            maleBar.Width =
                220;

            maleBar.Height =
                12;

            maleBar.Location =
                new Point(
                    80,
                    104
                );

            // Nữ
            Label female =
                new Label();

            female.Text =
                "Nữ";

            female.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold
                );

            female.Location =
                new Point(
                    30,
                    145
                );

            female.AutoSize =
                true;

            // Thanh Nữ
            Panel femaleBar =
                new Panel();

            femaleBar.BackColor =
                Color.FromArgb(
                    236,
                    72,
                    153
                );

            femaleBar.Width =
                150;

            femaleBar.Height =
                12;

            femaleBar.Location =
                new Point(
                    80,
                    149
                );

            panel.Controls.Add(male);
            panel.Controls.Add(maleBar);
            panel.Controls.Add(female);
            panel.Controls.Add(femaleBar);

            return panel;
        }

        // =====================================================
        // QUICK ACTION
        // =====================================================

        private Panel CreateQuickActionsPanel()
        {
            Panel panel =
                CreateWhitePanel();

            Label title =
                CreateSectionTitle(
                    "⚡  THAO TÁC NHANH"
                );

            title.Location =
                new Point(
                    20,
                    20
                );

            panel.Controls.Add(title);

            Button btnNhanVien =
                CreateActionButton(
                    "＋  Thêm nhân viên"
                );

            btnNhanVien.Location =
                new Point(
                    20,
                    65
                );

            btnNhanVien.Click +=
                (s, e) =>
                {
                    OpenForm(
                        new frmNhanVien()
                    );
                };

            Button btnPhongBan =
                CreateActionButton(
                    "＋  Thêm phòng ban"
                );

            btnPhongBan.Location =
                new Point(
                    20,
                    110
                );

            btnPhongBan.Click +=
                (s, e) =>
                {
                    OpenForm(
                        new frmPhongBan()
                    );
                };

            Button btnChamCong =
                CreateActionButton(
                    "📋  Chấm công"
                );

            btnChamCong.Location =
                new Point(
                    20,
                    155
                );

            btnChamCong.Click +=
                (s, e) =>
                {
                    OpenForm(
                        new frmChamCong()
                    );
                };

            Button btnLuong =
                CreateActionButton(
                    "💰  Quản lý bảng lương"
                );

            btnLuong.Location =
                new Point(
                    20,
                    200
                );

            btnLuong.Click +=
                (s, e) =>
                {
                    OpenForm(
                        new frmBangLuong()
                    );
                };

            panel.Controls.Add(btnNhanVien);
            panel.Controls.Add(btnPhongBan);
            panel.Controls.Add(btnChamCong);
            panel.Controls.Add(btnLuong);

            return panel;
        }

        // =====================================================
        // RECENT ACTIVITY
        // =====================================================

        private Panel CreateRecentActivityPanel()
        {
            Panel panel =
                CreateWhitePanel();

            Label title =
                CreateSectionTitle(
                    "📅  HOẠT ĐỘNG GẦN ĐÂY"
                );

            title.Location =
                new Point(
                    20,
                    15
                );

            panel.Controls.Add(title);

            Label activity =
                new Label();

            activity.Text =
                "●  Hệ thống đang hoạt động bình thường     Hôm nay\n\n" +
                "●  Dữ liệu nhân sự đã được cập nhật         Hôm nay\n\n" +
                "●  Tài khoản quản trị đăng nhập              Hôm nay";

            activity.Font =
                new Font(
                    "Segoe UI",
                    9
                );

            activity.ForeColor =
                Color.FromArgb(
                    75,
                    85,
                    99
                );

            activity.AutoSize =
                true;

            activity.Location =
                new Point(
                    25,
                    50
                );

            panel.Controls.Add(activity);

            return panel;
        }

        // =====================================================
        // SYSTEM STATUS
        // =====================================================

        private Panel CreateSystemStatusPanel()
        {
            Panel panel =
                CreateWhitePanel();

            Label title =
                CreateSectionTitle(
                    "🟢  TRẠNG THÁI HỆ THỐNG"
                );

            title.Location =
                new Point(
                    20,
                    15
                );

            panel.Controls.Add(title);

            Label status =
                new Label();

            status.Text =
                "Hệ thống đang hoạt động\n\n" +
                "● Cơ sở dữ liệu: Kết nối\n" +
                "● Máy chủ: Hoạt động\n" +
                "● Tài khoản: Bình thường";

            status.Font =
                new Font(
                    "Segoe UI",
                    9
                );

            status.ForeColor =
                Color.FromArgb(
                    75,
                    85,
                    99
                );

            status.AutoSize =
                true;

            status.Location =
                new Point(
                    25,
                    55
                );

            panel.Controls.Add(status);

            return panel;
        }

        // =====================================================
        // CREATE WHITE PANEL
        // =====================================================

        private Panel CreateWhitePanel()
        {
            Panel panel =
                new Panel();

            panel.BackColor =
                Color.White;

            panel.Dock =
                DockStyle.Fill;

            panel.Margin =
                new Padding(
                    8
                );

            return panel;
        }

        // =====================================================
        // SECTION TITLE
        // =====================================================

        private Label CreateSectionTitle(
            string text)
        {
            Label label =
                new Label();

            label.Text =
                text;

            label.Font =
                new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold
                );

            label.ForeColor =
                TextColor;

            label.AutoSize =
                true;

            return label;
        }

        // =====================================================
        // ACTION BUTTON
        // =====================================================

        private Button CreateActionButton(
            string text)
        {
            Button button =
                new Button();

            button.Text =
                text;

            button.Width =
                250;

            button.Height =
                35;

            button.FlatStyle =
                FlatStyle.Flat;

            button.FlatAppearance.BorderSize =
                0;

            button.BackColor =
                Color.FromArgb(
                    239,
                    246,
                    255
                );

            button.ForeColor =
                BlueColor;

            button.Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold
                );

            button.TextAlign =
                ContentAlignment.MiddleLeft;

            button.Padding =
                new Padding(
                    10,
                    0,
                    0,
                    0
                );

            button.Cursor =
                Cursors.Hand;

            return button;
        }

        // =====================================================
        // LOAD DATA
        // =====================================================

        private void LoadDashboardData()
        {
            try
            {
                using (
                    SqlConnection connection =
                    new SqlConnection(
                        connectionString
                    )
                )
                {
                    connection.Open();

                    lblNhanVien.Text =
                        GetCount(
                            connection,
                            "SELECT COUNT(*) FROM NhanVien"
                        ).ToString();

                    lblPhongBan.Text =
                        GetCount(
                            connection,
                            "SELECT COUNT(*) FROM PhongBan"
                        ).ToString();

                    lblChucVu.Text =
                        GetCount(
                            connection,
                            "SELECT COUNT(*) FROM ChucVu"
                        ).ToString();

                    lblTaiKhoan.Text =
                        GetCount(
                            connection,
                            "SELECT COUNT(*) FROM TaiKhoan"
                        ).ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu Dashboard.\n\n" +
                    ex.Message,
                    "Lỗi Dashboard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // GET COUNT
        // =====================================================

        private int GetCount(
            SqlConnection connection,
            string sql)
        {
            using (
                SqlCommand command =
                new SqlCommand(
                    sql,
                    connection
                )
            )
            {
                object result =
                    command.ExecuteScalar();

                if (
                    result == null ||
                    result == DBNull.Value
                )
                {
                    return 0;
                }

                return Convert.ToInt32(
                    result
                );
            }
        }

        // =====================================================
        // OPEN FORM
        // =====================================================

        private void OpenForm(
            Form form)
        {
            try
            {
                Form parent =
                    this.ParentForm;

                if (
                    parent != null &&
                    parent is frmMain
                )
                {
                    form.ShowDialog(
                        parent
                    );
                }
                else
                {
                    form.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể mở chức năng.\n\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}