using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DAL.Repositories;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class POSForm : Form
    {
        private ProductService _productService;
        private SaleService _saleService;
        private BindingList<CartItem> _cart;
        private DataGridView gridCart;
        private TextBox txtBarcode;
        private ListBox _lstSuggest;
        private Label lblTotalAmount;
        private TextBox txtPaidAmount;
        private Label lblChangeAmount;
        private Button btnCheckout;

        public POSForm()
        {
            _productService = new ProductService();
            _saleService = new SaleService();
            _cart = new BindingList<CartItem>();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Bán Hàng POS";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(236, 240, 241);

            // Left Panel (Cart + Search)
            Panel leftPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            
            Panel searchPanel = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
            Label lblSearch = new Label { Text = "Tìm/Quét Mã SP:", Top = 20, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 11) };
            txtBarcode = new TextBox { Top = 18, Left = 140, Width = 300, Font = new Font("Segoe UI", 12) };
            
            Button btnSearch = new Button { Text = "Tìm", Top = 17, Left = 450, Width = 80, Height = 30, BackColor = Color.FromArgb(41, 128, 185), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => {
                if (_lstSuggest.Visible && _lstSuggest.SelectedItem != null)
                {
                    var p = (Product)_lstSuggest.SelectedItem;
                    AddProductToCartByCode(p.Code);
                }
                else if (_lstSuggest.Visible && _lstSuggest.Items.Count > 0)
                {
                    var p = (Product)_lstSuggest.Items[0];
                    AddProductToCartByCode(p.Code);
                }
                else
                    AddProductToCartByCode(txtBarcode.Text);
            };
            
            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtBarcode);
            searchPanel.Controls.Add(btnSearch);

            _lstSuggest = new ListBox
            {
                Visible = false,
                Width = 300,
                Height = 200,
                Font = new Font("Segoe UI", 12),
                Left = 150, // 140 (search panel) + 10 (padding)
                Top = 70, // 60 (search panel) + 10 (padding)
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };
            _lstSuggest.MouseClick += (s, e) => {
                if (_lstSuggest.SelectedItem != null) {
                    var p = (Product)_lstSuggest.SelectedItem;
                    AddProductToCartByCode(p.Code);
                }
            };
            _lstSuggest.DoubleClick += (s, e) => {
                if (_lstSuggest.SelectedItem != null) {
                    var p = (Product)_lstSuggest.SelectedItem;
                    AddProductToCartByCode(p.Code);
                }
            };
            _lstSuggest.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Enter && _lstSuggest.SelectedItem != null) {
                    var p = (Product)_lstSuggest.SelectedItem;
                    AddProductToCartByCode(p.Code);
                    e.Handled = true; e.SuppressKeyPress = true;
                }
            };

            txtBarcode.KeyDown += TxtBarcode_KeyDown;
            txtBarcode.TextChanged += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtBarcode.Text)) {
                    _lstSuggest.Visible = false;
                    return;
                }
                var matched = _productService.Search(txtBarcode.Text).Take(8).ToList();
                if (matched.Count > 0) {
                    _lstSuggest.DataSource = null; // Avoid Index -1 exception
                    _lstSuggest.DisplayMember = "Name";
                    _lstSuggest.DataSource = matched;
                    _lstSuggest.Visible = true;
                    _lstSuggest.BringToFront();
                } else {
                    _lstSuggest.Visible = false;
                }
            };

            gridCart = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowTemplate = { Height = 40 },
                ColumnHeadersHeight = 40,
                EnableHeadersVisualStyles = false,
                GridColor = Color.LightGray,
                BorderStyle = BorderStyle.None,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(240, 240, 240) },
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 11) }
            };
            gridCart.CellValueChanged += GridCart_CellValueChanged;

            leftPanel.Controls.Add(_lstSuggest);
            leftPanel.Controls.Add(gridCart);
            leftPanel.Controls.Add(searchPanel);
            
            _lstSuggest.BringToFront();

            // Right Panel (Checkout)
            Panel rightPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 350,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            Label lblTitle = new Label { Text = "THANH TOÁN", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Top = 20, Left = 20 };
            
            Label lblTotalText = new Label { Text = "Tổng Tiền:", Font = new Font("Segoe UI", 12), AutoSize = true, Top = 80, Left = 20 };
            lblTotalAmount = new Label { Text = "0", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = Color.FromArgb(192, 57, 43), AutoSize = true, Top = 100, Left = 20 };

            Label lblPaidText = new Label { Text = "Khách Đưa:", Font = new Font("Segoe UI", 12), AutoSize = true, Top = 160, Left = 20 };
            txtPaidAmount = new TextBox { Top = 185, Left = 20, Width = 310, Font = new Font("Segoe UI", 18) };
            txtPaidAmount.TextChanged += TxtPaidAmount_TextChanged;

            Label lblChangeText = new Label { Text = "Tiền Thừa:", Font = new Font("Segoe UI", 12), AutoSize = true, Top = 240, Left = 20 };
            lblChangeAmount = new Label { Text = "0", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(46, 204, 113), AutoSize = true, Top = 265, Left = 20 };

            btnCheckout = new Button
            {
                Text = "Hoàn Tất (F9)",
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.Click += BtnCheckout_Click;

            rightPanel.Controls.Add(lblTitle);
            rightPanel.Controls.Add(lblTotalText);
            rightPanel.Controls.Add(lblTotalAmount);
            rightPanel.Controls.Add(lblPaidText);
            rightPanel.Controls.Add(txtPaidAmount);
            rightPanel.Controls.Add(lblChangeText);
            rightPanel.Controls.Add(lblChangeAmount);
            rightPanel.Controls.Add(btnCheckout);

            this.Controls.Add(leftPanel);
            this.Controls.Add(rightPanel);

            BindGrid();
        }

        private void BindGrid()
        {
            if (gridCart.DataSource == null)
            {
                gridCart.DataSource = _cart;
                
                if (gridCart.Columns.Count > 0)
                {
                    gridCart.Columns["ProductId"].Visible = false;
                    gridCart.Columns["ProductCode"].HeaderText = "Mã SP";
                    gridCart.Columns["ProductCode"].ReadOnly = true;
                    gridCart.Columns["ProductName"].HeaderText = "Tên Sản Phẩm";
                    gridCart.Columns["ProductName"].ReadOnly = true;
                    gridCart.Columns["Unit"].HeaderText = "ĐVT";
                    gridCart.Columns["Unit"].ReadOnly = true;
                    gridCart.Columns["Price"].HeaderText = "Đơn Giá";
                    gridCart.Columns["Price"].ReadOnly = true;
                    gridCart.Columns["Quantity"].HeaderText = "SL";
                    gridCart.Columns["Total"].HeaderText = "Thành Tiền";
                    gridCart.Columns["Total"].ReadOnly = true;
                }
            }
            // Fire changed event to refresh totals and view
            _cart.ResetBindings(); 
            
            CalculateTotal();
        }

        private void AddProductToCartByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return;

            var product = _productService.GetProductByCode(code);
            if (product != null)
            {
                var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.Id);
                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    _cart.Add(new CartItem
                    {
                        ProductId = product.Id,
                        ProductCode = product.Code,
                        ProductName = product.Name,
                        Unit = product.Unit,
                        Price = product.RetailPrice,
                        Quantity = 1
                    });
                }
                BindGrid();
                txtBarcode.Clear();
                txtBarcode.Focus();
                _lstSuggest.Visible = false;
            }
            else
            {
                MessageBox.Show("Không tìm thấy sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TxtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && _lstSuggest.Visible && _lstSuggest.Items.Count > 0)
            {
                _lstSuggest.Focus();
                _lstSuggest.SelectedIndex = 0;
                e.Handled = true; e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (_lstSuggest.Visible && _lstSuggest.Items.Count > 0) {
                    var p = (Product)_lstSuggest.Items[0];
                    AddProductToCartByCode(p.Code);
                } else {
                    AddProductToCartByCode(txtBarcode.Text);
                }
            }
        }

        private void GridCart_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                BindGrid();
            }
        }

        private void CalculateTotal()
        {
            decimal total = _cart.Sum(x => x.Total);
            lblTotalAmount.Text = total.ToString("N0");
            CalculateChange(total);
        }

        private void TxtPaidAmount_TextChanged(object sender, EventArgs e)
        {
            decimal total = _cart.Sum(x => x.Total);
            CalculateChange(total);
        }

        private void CalculateChange(decimal total)
        {
            if (decimal.TryParse(txtPaidAmount.Text, out decimal paid))
            {
                decimal change = paid - total;
                lblChangeAmount.Text = change > 0 ? change.ToString("N0") : "0";
                lblChangeAmount.ForeColor = change >= 0 ? Color.FromArgb(46, 204, 113) : Color.Red;
            }
            else
            {
                lblChangeAmount.Text = "0";
            }
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0) return;

            decimal total = _cart.Sum(x => x.Total);
            decimal.TryParse(txtPaidAmount.Text, out decimal paid);

            try
            {
                string invoiceCode;
                // Currently assuming single user app, replace 1 with AuthService.CurrentUser.Id
                int userId = AuthService.CurrentUser != null ? AuthService.CurrentUser.Id : 1; 

                bool success = _saleService.Checkout(userId, total, 0, paid, "CASH", _cart.ToList(), out invoiceCode);
                
                if (success)
                {
                    MessageBox.Show($"Thanh toán thành công! Mã HĐ: {invoiceCode}", "Hoàn Tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _cart.Clear();
                    BindGrid();
                    txtPaidAmount.Clear();
                    txtBarcode.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi Thanh Toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9)
            {
                BtnCheckout_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
