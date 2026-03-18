using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;

namespace GroceryStore.GUI.Forms
{
    public class ReportForm : Form
    {
        private ReportService _service;
        private DataGridView gridRevenue;
        private DataGridView gridTopProducts;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Button btnFilter;

        public ReportForm()
        {
            _service = new ReportService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Báo Cáo Thống Kê";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 246, 250);

            Label lblTitle = new Label { Text = "BÁO CÁO DOANH THU", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };

            Panel filterPanel = new Panel { Location = new Point(20, 60), Width = 1000, Height = 50, BackColor = Color.White, Padding = new Padding(10) };
            Label lblFrom = new Label { Text = "Từ ngày:", Location = new Point(10, 15), AutoSize = true, Font = new Font("Segoe UI", 11) };
            dtpFrom = new DateTimePicker { Location = new Point(80, 12), Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 11) };
            dtpFrom.Value = DateTime.Today.AddDays(-30);

            Label lblTo = new Label { Text = "Đến ngày:", Location = new Point(250, 15), AutoSize = true, Font = new Font("Segoe UI", 11) };
            dtpTo = new DateTimePicker { Location = new Point(330, 12), Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 11) };
            dtpTo.Value = DateTime.Today;

            btnFilter = new Button { Text = "Lọc Dữ Liệu", Location = new Point(500, 10), Width = 120, Height = 30, BackColor = Color.FromArgb(41, 128, 185), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnFilter.FlatAppearance.BorderSize = 0;
            btnFilter.Click += (s, e) => LoadData();

            filterPanel.Controls.Add(lblFrom);
            filterPanel.Controls.Add(dtpFrom);
            filterPanel.Controls.Add(lblTo);
            filterPanel.Controls.Add(dtpTo);
            filterPanel.Controls.Add(btnFilter);

            TabControl tabControl = new TabControl
            {
                Location = new Point(20, 120),
                Size = new Size(this.Width - 40, this.Height - 140),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 11)
            };

            TabPage tabRevenue = new TabPage("Doanh Thu Theo Ngày") { BackColor = Color.White };
            TabPage tabProducts = new TabPage("Sản Phẩm Bán Chạy") { BackColor = Color.White };

            gridRevenue = CreateGrid();
            gridTopProducts = CreateGrid();

            tabRevenue.Controls.Add(gridRevenue);
            tabProducts.Controls.Add(gridTopProducts);

            tabControl.TabPages.Add(tabRevenue);
            tabControl.TabPages.Add(tabProducts);

            this.Controls.Add(lblTitle);
            this.Controls.Add(filterPanel);
            this.Controls.Add(tabControl);

            LoadData(); // Initial load
            LoadTopProducts();
        }

        private DataGridView CreateGrid()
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
                GridColor = Color.LightGray,
                RowTemplate = { Height = 40 },
                ColumnHeadersHeight = 40,
                EnableHeadersVisualStyles = false,
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10), Padding = new Padding(5) },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(240, 240, 240) }
            };
        }

        private void LoadData()
        {
            gridRevenue.DataSource = _service.GetRevenueReport(dtpFrom.Value, dtpTo.Value);
            FormatCurrencyColumns(gridRevenue);
        }

        private void LoadTopProducts()
        {
            gridTopProducts.DataSource = _service.GetTopSellingProducts();
            FormatCurrencyColumns(gridTopProducts);
        }

        private void FormatCurrencyColumns(DataGridView grid)
        {
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Name.Contains("Tiền") || col.Name.Contains("Thu") || col.Name.Contains("Giá") || col.Name.Contains("Nợ"))
                {
                    col.DefaultCellStyle.Format = "N0";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }
    }
}
