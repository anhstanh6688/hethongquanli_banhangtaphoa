using System;
using System.Collections.Generic;
using System.ComponentModel;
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
        private SupplierService _supplierService;
        private BindingList<PurchaseItem> _items;

        private DataGridView gridItems;
        private TextBox txtBarcode;
        private ComboBox cbProductSearch;
        private ComboBox cbSupplier;
        private Label lblTotalAmount;
        private TextBox txtPaidAmount;
        private Label lblDebtAmount;
        private Button btnSave;

        public PurchaseForm()
        {
            _productService = new ProductService();
            _purchaseService = new PurchaseService();
            _supplierService = new SupplierService();
            _items = new BindingList<PurchaseItem>();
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
            
            Panel searchPanel = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = Color.White };
            
            Label lblSearchBarcode = new Label { Text = "Hoặc Quét Mã Vạch:", Top = 50, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtBarcode = new TextBox { Top = 48, Left = 140, Width = 300, Font = new Font("Segoe UI", 11) };
            txtBarcode.KeyDown += TxtBarcode_KeyDown;

            Label lblSearchName = new Label { Text = "Tìm / Chọn Tên SP:", Top = 15, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 10) };
            cbProductSearch = new ComboBox { Top = 13, Left = 140, Width = 300, Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDown, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems };
            var products = _productService.Search("");
            cbProductSearch.DataSource = products;
            cbProductSearch.DisplayMember = "Name";
            cbProductSearch.ValueMember = "Code";

            Button btnAddProduct = new Button { Text = "Thêm SP", Top = 12, Left = 450, Width = 80, Height = 30, BackColor = Color.FromArgb(41, 128, 185), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAddProduct.FlatAppearance.BorderSize = 0;
            btnAddProduct.Click += (s, e) => {
                if (cbProductSearch.SelectedValue != null)
                    AddProduct(cbProductSearch.SelectedValue.ToString());
            };

            Button btnAddNewProduct = new Button { Text = "+", Top = 12, Left = 535, Width = 30, Height = 30, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            btnAddNewProduct.FlatAppearance.BorderSize = 0;
            btnAddNewProduct.Cursor = Cursors.Hand;
            btnAddNewProduct.Click += (s, e) => {
                var frm = new ProductAddEditForm();
                frm.ShowDialog();
                if(frm.IsSaved) {
                    cbProductSearch.DataSource = _productService.Search("");
                }
            };
            
            searchPanel.Controls.Add(lblSearchBarcode);
            searchPanel.Controls.Add(txtBarcode);
            searchPanel.Controls.Add(lblSearchName);
            searchPanel.Controls.Add(cbProductSearch);
            searchPanel.Controls.Add(btnAddProduct);
            searchPanel.Controls.Add(btnAddNewProduct);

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
            
            Label lblNCC = new Label { Text = "Nhà Cấp *:", Font = new Font("Segoe UI", 11), AutoSize = true, Top = 70, Left = 20 };
            cbSupplier = new ComboBox { Top = 70, Left = 110, Width = 180, Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
            cbSupplier.DataSource = _supplierService.GetAll();
            cbSupplier.DisplayMember = "Name";
            cbSupplier.ValueMember = "Id";

            Button btnAddNewSupplier = new Button { Text = "+", Top = 69, Left = 295, Width = 30, Height = 30, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            btnAddNewSupplier.FlatAppearance.BorderSize = 0;
            btnAddNewSupplier.Cursor = Cursors.Hand;
            btnAddNewSupplier.Click += (s, e) => {
                var frm = new SupplierAddEditForm();
                frm.ShowDialog();
                if(frm.IsSaved) {
                    cbSupplier.DataSource = _supplierService.GetAll();
                }
            };
            
            Label lblTotalText = new Label { Text = "Tổng Tiền:", Font = new Font("Segoe UI", 11), AutoSize = true, Top = 120, Left = 20 };
            lblTotalAmount = new Label { Text = "0", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(41, 128, 185), AutoSize = true, Top = 140, Left = 20 };

            Label lblPaidText = new Label { Text = "Đã Thanh Toán:", Font = new Font("Segoe UI", 11), AutoSize = true, Top = 200, Left = 20 };
            txtPaidAmount = new TextBox { Top = 225, Left = 20, Width = 310, Font = new Font("Segoe UI", 14), Text = "0" };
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
            rightPanel.Controls.Add(cbSupplier);
            rightPanel.Controls.Add(btnAddNewSupplier);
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
            if (gridItems.DataSource == null)
            {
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
            }
            
            _items.ResetBindings();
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
                _items.ResetItem(e.RowIndex);
                CalculateTotal();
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

                if (cbSupplier.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn nhà cung cấp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int supplierId = (int)cbSupplier.SelectedValue;

                bool success = _purchaseService.CreatePurchase(userId, supplierId, total, paid, _items.ToList(), "Nhập hàng", out orderCode);
                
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
