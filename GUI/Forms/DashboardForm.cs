using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;

namespace GroceryStore.GUI.Forms
{
    public class DashboardForm : Form
    {
        private Panel sidebar;
        private Panel topbar;
        private Panel mainContent;

        public DashboardForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Phần Mềm Quản Lý Tạp Hóa";
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1024, 768);
            this.BackColor = Color.FromArgb(245, 246, 250);

            // Sidebar
            sidebar = new Panel
            {
                Width = 220,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(43, 87, 154)
            };

            Label lblLogo = new Label
            {
                Text = "CỬA HÀNG\nQUANG THỦY",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 80,
                TextAlign = ContentAlignment.MiddleCenter
            };
            sidebar.Controls.Add(lblLogo);

            // Add Sidebar Buttons
            AddMenuButton("Trang Chủ", 1, BtnHome_Click);
            AddMenuButton("Bán Hàng (POS)", 2, BtnPOS_Click);
            AddMenuButton("Hóa Đơn Bán", 3, BtnInvoices_Click);
            AddMenuButton("Sản Phẩm", 4, BtnProducts_Click);
            AddMenuButton("Khách Hàng", 5, BtnCustomers_Click);
            AddMenuButton("Công Nợ Khách Hàng", 6, BtnCustomerDebt_Click);
            AddMenuButton("Nhập Hàng Mới", 7, BtnPurchase_Click);
            AddMenuButton("Lịch Sử Nhập Hàng", 8, BtnPurchaseHistory_Click);
            AddMenuButton("Công Nợ Nhà Cung Cấp", 9, BtnSupplierDebt_Click);
            AddMenuButton("Thu / Chi Khác", 10, BtnExpenses_Click);
            AddMenuButton("Kho Hàng", 11, BtnInventory_Click);
            AddMenuButton("Báo Cáo", 12, BtnReports_Click);
            AddMenuButton("Cấu Hình Hệ Thống", 13, BtnAdmin_Click);

            // Topbar
            topbar = new Panel
            {
                Height = 60,
                Dock = DockStyle.Top,
                BackColor = Color.White
            };

            Label lblWelcome = new Label
            {
                Text = $"Xin chào, {AuthService.CurrentUser?.FullName} ({AuthService.CurrentRole?.RoleName})",
                Font = new Font("Segoe UI", 12),
                AutoSize = true,
                Location = new Point(20, 20),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            Button btnLogout = new Button
            {
                Text = "Đăng xuất",
                Width = 100,
                Height = 35,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Location = new Point(this.ClientSize.Width - 120, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += BtnLogout_Click;

            topbar.Controls.Add(lblWelcome);
            topbar.Controls.Add(btnLogout);

            // Main Content Area
            mainContent = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            this.Controls.Add(mainContent);
            this.Controls.Add(topbar);
            this.Controls.Add(sidebar);

            LoadDashboardWidgets();
        }

        private Button _activeMenuButton = null;

        private void AddMenuButton(string text, int order, EventHandler onClick)
        {
            Button btn = new Button
            {
                Text = "  " + text,
                Dock = DockStyle.Top,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 110, 180);
            
            if (onClick != null)
            {
                btn.Click += (s, e) => 
                {
                    if (_activeMenuButton != null)
                    {
                        _activeMenuButton.BackColor = Color.Transparent;
                        _activeMenuButton.Font = new Font("Segoe UI", 11);
                    }
                    _activeMenuButton = btn;
                    _activeMenuButton.BackColor = Color.FromArgb(60, 110, 180);
                    _activeMenuButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                    
                    onClick(s, e);
                };
            }
            
            sidebar.Controls.Add(btn);
            btn.BringToFront(); // Ensure correct ordering
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var auth = new AuthService();
            auth.Logout();
            this.Hide();
            var login = new LoginForm();
            if (login.ShowDialog() == DialogResult.OK || login.IsAuthenticated)
            {
                this.Controls.Clear();
                InitializeComponent();
                this.Show();
            }
            else
            {
                Application.Exit();
            }
        }

        private DashboardService _dashboardService = new DashboardService();

        private void LoadDashboardWidgets()
        {
            // Title
            Label lblTitle = new Label
            {
                Text = "TỔNG QUAN HÔM NAY",
                Font = new Font("Segoe UI Black", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 87, 154),
                AutoSize = true,
                Location = new Point(20, 20)
            };
            
            // Cards Panel (FlowLayout)
            FlowLayoutPanel flowPanel = new FlowLayoutPanel
            {
                Location = new Point(20, 80),
                Size = new Size(this.ClientSize.Width - 260, 140),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoScroll = false,
                WrapContents = false
            };

            decimal todayRev = _dashboardService.GetTodayRevenue();
            int todayOrders = _dashboardService.GetTodayOrderCount();
            int lowStock = _dashboardService.GetLowStockProductCount();
            decimal totalDebt = _dashboardService.GetTotalCustomerDebt();

            flowPanel.Controls.Add(CreateWidget("DOANH THU HN", todayRev.ToString("N0") + " ₫", Color.FromArgb(46, 204, 113)));
            flowPanel.Controls.Add(CreateWidget("ĐƠN HÀNG HN", todayOrders.ToString(), Color.FromArgb(52, 152, 219)));
            flowPanel.Controls.Add(CreateWidget("SẮP HẾT HÀNG", lowStock.ToString(), Color.FromArgb(243, 156, 18)));
            flowPanel.Controls.Add(CreateWidget("KHÁCH NỢ", totalDebt.ToString("N0") + " ₫", Color.FromArgb(231, 76, 60)));

            // Bottom Area (TableLayoutPanel)
            TableLayoutPanel tlp = new TableLayoutPanel
            {
                Location = new Point(20, 240),
                Size = new Size(this.ClientSize.Width - 280, this.ClientSize.Height - 300),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 2,
                RowCount = 1
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Section 1: Top Products
            Panel pnlTopProducts = CreateSectionPanel("TOP 5 SẢN PHẨM BÁN CHẠY (THÁNG)", Color.FromArgb(142, 68, 173), out Panel innerTop);
            DataGridView gridTopProducts = CreateStyledGrid();
            gridTopProducts.DataSource = _dashboardService.GetTop5ProductsCurrentMonth();
            innerTop.Controls.Add(gridTopProducts);
            gridTopProducts.BringToFront();

            // Section 2: Recent Transactions
            Panel pnlRecent = CreateSectionPanel("GIAO DỊCH GẦN ĐÂY", Color.FromArgb(41, 128, 185), out Panel innerRecent);
            DataGridView gridRecent = CreateStyledGrid();
            gridRecent.DataSource = _dashboardService.GetRecentTransactions();
            if (gridRecent.Columns.Contains("Thời Gian")) gridRecent.Columns["Thời Gian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            if (gridRecent.Columns.Contains("Giá Trị")) gridRecent.Columns["Giá Trị"].DefaultCellStyle.Format = "N0";
            innerRecent.Controls.Add(gridRecent);
            gridRecent.BringToFront();

            tlp.Controls.Add(pnlTopProducts, 0, 0);
            tlp.Controls.Add(pnlRecent, 1, 0);

            mainContent.Controls.Add(lblTitle);
            mainContent.Controls.Add(flowPanel);
            mainContent.Controls.Add(tlp);
        }

        private DataGridView CreateStyledGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(230, 230, 230),
                RowTemplate = { Height = 45 },
                ColumnHeadersHeight = 50,
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle 
                { 
                    Font = new Font("Segoe UI", 11, FontStyle.Bold), 
                    BackColor = Color.FromArgb(245, 246, 250),
                    ForeColor = Color.FromArgb(64, 64, 64),
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Padding = new Padding(10, 0, 0, 0)
                },
                DefaultCellStyle = new DataGridViewCellStyle 
                { 
                    Font = new Font("Segoe UI", 11),
                    ForeColor = Color.Black,
                    SelectionBackColor = Color.FromArgb(220, 235, 252),
                    SelectionForeColor = Color.Black,
                    Padding = new Padding(10, 0, 0, 0)
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(250, 250, 252)
                }
            };
        }

        private Panel CreateSectionPanel(string title, Color accentColor, out Panel containerForGrid)
        {
            Panel pnlOuter = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 20, 0),
                BackColor = Color.FromArgb(220, 220, 220), 
                Padding = new Padding(1) 
            };

            Panel pnlInner = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
            
            Label lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = accentColor,
                Dock = DockStyle.Top,
                Height = 35,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Panel separator = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(230, 230, 230) };
            Panel spacer = new Panel { Dock = DockStyle.Top, Height = 15 };

            pnlInner.Controls.Add(spacer);
            pnlInner.Controls.Add(separator);
            pnlInner.Controls.Add(lbl);

            pnlOuter.Controls.Add(pnlInner);
            
            containerForGrid = pnlInner;
            return pnlOuter;
        }

        private Panel CreateWidget(string title, string value, Color color)
        {
            Panel pnlOuter = new Panel
            {
                Size = new Size(this.ClientSize.Width >= 1200 ? 250 : 220, 130),
                Margin = new Padding(0, 0, 20, 20),
                BackColor = Color.FromArgb(220, 220, 220),
                Padding = new Padding(1)
            };

            Panel pnl = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
            };

            Panel topColor = new Panel
            {
                Height = 6,
                Dock = DockStyle.Top,
                BackColor = color
            };

            Label lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 25)
            };

            Label lblValue = new Label
            {
                Text = value,
                ForeColor = color,
                Font = new Font("Segoe UI Black", 24, FontStyle.Bold),
                AutoSize = false,
                Width = pnlOuter.Width - 40,
                Height = 45,
                Location = new Point(18, 55),
                AutoEllipsis = true
            };

            pnl.Controls.Add(topColor);
            pnl.Controls.Add(lblTitle);
            pnl.Controls.Add(lblValue);
            
            pnlOuter.Controls.Add(pnl);

            return pnlOuter;
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            LoadDashboardWidgets();
        }

        private void BtnProducts_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            ProductListForm frm = new ProductListForm();
            mainContent.Controls.Add(frm);
            frm.Show();
        }

        private void BtnPOS_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            POSForm frm = new POSForm();
            mainContent.Controls.Add(frm);
            frm.Show();
        }

        private void BtnInvoices_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            // Need current user ID. Just use a placeholder or get from AuthService
            InvoiceListForm frm = new InvoiceListForm(AuthService.CurrentUser?.Id ?? 1);
            mainContent.Controls.Add(frm);
            frm.Show();
        }

        private void BtnPurchase_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            PurchaseForm frm = new PurchaseForm();
            mainContent.Controls.Add(frm);
            frm.Show();
        }

        private void BtnPurchaseHistory_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            PurchaseHistoryForm frm = new PurchaseHistoryForm(AuthService.CurrentUser?.Id ?? 1);
            mainContent.Controls.Add(frm);
            frm.Show();
        }

        private void BtnSuppliers_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            SupplierForm frm = new SupplierForm();
            mainContent.Controls.Add(frm);
            frm.Show();
        }

        private void BtnCustomers_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            CustomerForm frm = new CustomerForm();
            mainContent.Controls.Add(frm);
            frm.Show();
        }

        private void BtnCustomerDebt_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            CustomerDebtForm frm = new CustomerDebtForm(AuthService.CurrentUser?.Id ?? 1);
            mainContent.Controls.Add(frm);
            frm.Show();
        }

        private void BtnSupplierDebt_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            SupplierDebtForm frm = new SupplierDebtForm(AuthService.CurrentUser?.Id ?? 1);
            mainContent.Controls.Add(frm);
            frm.Show();
        }

        private void BtnExpenses_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            ExpenseForm frm = new ExpenseForm(AuthService.CurrentUser?.Id ?? 1);
            mainContent.Controls.Add(frm);
            frm.Show();
        }

        private void BtnInventory_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            InventoryForm frm = new InventoryForm();
            mainContent.Controls.Add(frm);
            frm.Show();
        }

        private void BtnReports_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            ReportForm frm = new ReportForm();
            mainContent.Controls.Add(frm);
            frm.Show();
        }

        private void BtnAdmin_Click(object sender, EventArgs e)
        {
            mainContent.Controls.Clear();
            SystemAdminForm frm = new SystemAdminForm();
            mainContent.Controls.Add(frm);
            frm.Show();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
