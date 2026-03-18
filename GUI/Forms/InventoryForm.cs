using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;

namespace GroceryStore.GUI.Forms
{
    public class InventoryForm : Form
    {
        private InventoryService _service;
        private DataGridView gridStock;
        private DataGridView gridHistory;

        public InventoryForm()
        {
            _service = new InventoryService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản Lý Tồn Kho";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 246, 250);

            Label lblTitle = new Label { Text = "QUẢN LÝ TỒN KHO", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };

            TabControl tabControl = new TabControl
            {
                Location = new Point(20, 60),
                Size = new Size(this.Width - 40, this.Height - 80),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 11)
            };

            TabPage tabStock = new TabPage("Tồn Kho Hiện Tại") { BackColor = Color.White };
            TabPage tabHistory = new TabPage("Lịch Sử Ra Vào Kho") { BackColor = Color.White };
            TabPage tabStockCheck = new TabPage("Phiếu Kiểm Kê") { BackColor = Color.White };

            gridStock = CreateGrid();
            gridHistory = CreateGrid();

            tabStock.Controls.Add(gridStock);
            tabHistory.Controls.Add(gridHistory);

            StockCheckHistoryForm frmCheck = new StockCheckHistoryForm(AuthService.CurrentUser?.Id ?? 1)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabStockCheck.Controls.Add(frmCheck);
            frmCheck.Show();

            tabControl.TabPages.Add(tabStock);
            tabControl.TabPages.Add(tabHistory);
            tabControl.TabPages.Add(tabStockCheck);

            this.Controls.Add(lblTitle);
            this.Controls.Add(tabControl);

            LoadData();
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
            gridStock.DataSource = _service.GetCurrentStock();
            gridHistory.DataSource = _service.GetTransactionHistory();

            // Color code low stock
            gridStock.CellFormatting += (s, e) =>
            {
                if (gridStock.Columns[e.ColumnIndex].Name == "Trạng Thái" && e.Value != null)
                {
                    if (e.Value.ToString() == "Cảnh Báo")
                    {
                        e.CellStyle.ForeColor = Color.Red;
                        e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }
                }
            };
        }
    }
}
