using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DAL.Repositories;

namespace GroceryStore.GUI.Forms
{
    public class PurchaseForm : Form
    {
        private ProductService _productService;
        private PurchaseService _purchaseService;
        private List<PurchaseItem> _items;

        private DataGridView gridItems;
        private TextBox txtBarcode;
        private Label lblTotalAmount;
        private TextBox txtPaidAmount;
        private Label lblDebtAmount;
        private Button btnSave;

        public PurchaseForm()
        {
            _productService = new ProductService();
            _purchaseService = new PurchaseService();
            _items = new List<PurchaseItem>();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Nhập Hàng (Purchase)";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            // Left Panel (Cart + Search)
            Panel leftPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            
            Panel searchPanel = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
            Label lblSearch = new Label { Text = "Tìm Mã SP Nhập:", Top = 20, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 11) };
            txtBarcode = new TextBox { Top = 18, Left = 140, Width = 300, Font = new Font("Segoe UI", 12) };
            txtBarcode.KeyDown += TxtBarcode_KeyDown;
            Button btnSearch = new Button { Text = "Thêm", Top = 17, Left = 450, Width = 80, Height = 30, BackColor = Color.FromArgb(41, 128, 185), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => AddProduct(txtBarcode.Text);
            
            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtBarcode);
            searchPanel.Controls.Add(btnSearch);

            gridItems = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.CellSelect,
                RowTemplate = { Height = 40 },
                ColumnHeadersHeight = 40,
                EnableHeadersVisualStyles = false,
                GridColor = Color.LightGray,
                BorderStyle = BorderStyle.None,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(240, 240, 240) },
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 11) }
            };
            gridItems.CellValueChanged += GridItems_CellValueChanged;

            leftPanel.Controls.Add(gridItems);
            leftPanel.Controls.Add(searchPanel);

            // Right Panel (Summary)
            Panel rightPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 350,
                BackColor = Color.FromArgb(245, 246, 250),
                Padding = new Padding(15)
            };

            Label lblTitle = new Label { Text = "THÔNG TIN PHIẾU", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Top = 20, Left = 20 };
            
            Label lblNCC = new Label { Text = "Nhà Cung Cấp:", Font = new Font("Segoe UI", 11), AutoSize = true, Top = 70, Left = 20 };
            Label lblNCCValue = new Label { Text = "Mặc định NCC001", Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true, Top = 70, Left = 130 }; // simplified for demo
            
            Label lblTotalText = new Label { Text = "Tổng Tiền:", Font = new Font("Segoe UI", 11), AutoSize = true, Top = 120, Left = 20 };
            lblTotalAmount = new Label { Text = "0", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(41, 128, 185), AutoSize = true, Top = 140, Left = 20 };

            Label lblPaidText = new Label { Text = "Đã Thanh Toán:", Font = new Font("Segoe UI", 11), AutoSize = true, Top = 200, Left = 20 };
            txtPaidAmount = new TextBox { Top = 225, Left = 20, Width = 310, Font = new Font("Segoe UI", 14) };
            txtPaidAmount.TextChanged += TxtPaidAmount_TextChanged;

            Label lblDebtText = new Label { Text = "Tính vào công nợ:", Font = new Font("Segoe UI", 11), AutoSize = true, Top = 270, Left = 20 };
            lblDebtAmount = new Label { Text = "0", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(231, 76, 60), AutoSize = true, Top = 295, Left = 20 };

            btnSave = new Button
            {
                Text = "Lưu Phiếu Nhập",
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            rightPanel.Controls.Add(lblTitle);
            rightPanel.Controls.Add(lblNCC);
            rightPanel.Controls.Add(lblNCCValue);
            rightPanel.Controls.Add(lblTotalText);
            rightPanel.Controls.Add(lblTotalAmount);
            rightPanel.Controls.Add(lblPaidText);
            rightPanel.Controls.Add(txtPaidAmount);
            rightPanel.Controls.Add(lblDebtText);
            rightPanel.Controls.Add(lblDebtAmount);
            rightPanel.Controls.Add(btnSave);

            this.Controls.Add(leftPanel);
            this.Controls.Add(rightPanel);

            BindGrid();
        }

        private void BindGrid()
        {
            gridItems.DataSource = null;
            gridItems.DataSource = _items;
            
            if (gridItems.Columns.Count > 0)
            {
                gridItems.Columns["ProductId"].Visible = false;
                gridItems.Columns["ProductCode"].HeaderText = "Mã SP";
                gridItems.Columns["ProductCode"].ReadOnly = true;
                gridItems.Columns["ProductName"].HeaderText = "Tên Sản Phẩm";
                gridItems.Columns["ProductName"].ReadOnly = true;
                gridItems.Columns["ImportPrice"].HeaderText = "Giá Nhập";
                gridItems.Columns["Quantity"].HeaderText = "SL Nhập";
                gridItems.Columns["Total"].HeaderText = "Thành Tiền";
                gridItems.Columns["Total"].ReadOnly = true;
            }
            CalculateTotal();
        }

        private void AddProduct(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return;

            var product = _productService.GetProductByCode(code);
            if (product != null)
            {
                var existing = _items.FirstOrDefault(c => c.ProductId == product.Id);
                if (existing != null)
                {
                    existing.Quantity++;
                }
                else
                {
                    _items.Add(new PurchaseItem
                    {
                        ProductId = product.Id,
                        ProductCode = product.Code,
                        ProductName = product.Name,
                        ImportPrice = product.ImportPrice == 0 ? 1000 : product.ImportPrice,
                        Quantity = 1
                    });
                }
                BindGrid();
                txtBarcode.Clear();
                txtBarcode.Focus();
            }
            else
            {
                MessageBox.Show("Không tìm thấy sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TxtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                AddProduct(txtBarcode.Text);
            }
        }

        private void GridItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                BindGrid();
            }
        }

        private void CalculateTotal()
        {
            decimal total = _items.Sum(x => x.Total);
            lblTotalAmount.Text = total.ToString("N0");
            CalculateDebt(total);
        }

        private void TxtPaidAmount_TextChanged(object sender, EventArgs e)
        {
            decimal total = _items.Sum(x => x.Total);
            CalculateDebt(total);
        }

        private void CalculateDebt(decimal total)
        {
            if (decimal.TryParse(txtPaidAmount.Text, out decimal paid))
            {
                decimal debt = total - paid;
                lblDebtAmount.Text = debt > 0 ? debt.ToString("N0") : "0";
            }
            else
            {
                lblDebtAmount.Text = total.ToString("N0");
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (_items.Count == 0) return;

            decimal total = _items.Sum(x => x.Total);
            decimal.TryParse(txtPaidAmount.Text, out decimal paid);

            try
            {
                string orderCode;
                int userId = AuthService.CurrentUser != null ? AuthService.CurrentUser.Id : 1; 
                int supplierId = 1; // Default Supplier 'NCC001'

                bool success = _purchaseService.CreatePurchase(userId, supplierId, total, paid, _items, "Nhập hàng", out orderCode);
                
                if (success)
                {
                    MessageBox.Show($"Nhập hàng thành công! Mã Phiếu: {orderCode}", "Hoàn Tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _items.Clear();
                    BindGrid();
                    txtPaidAmount.Clear();
                    txtBarcode.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
