using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;
using System.Collections.Generic;

namespace GroceryStore.GUI.Forms
{
    public class ProductAddEditForm : Form
    {
        private ProductService _productService;
        private CategoryService _categoryService;
        private Product _currentProduct;

        private TextBox txtCode, txtBarcode, txtName, txtShortName, txtUnit, txtImportPrice, txtRetailPrice, txtWholesalePrice, txtMinStock, txtLocation, txtNotes;
        private ComboBox cbCategory, cbStatus;
        private DateTimePicker dtpExpiryDate;
        private CheckBox chkHasExpiry;
        private Button btnSave, btnCancel;

        public bool IsSaved { get; private set; } = false;

        public ProductAddEditForm(Product product = null)
        {
            _productService = new ProductService();
            _categoryService = new CategoryService();
            _currentProduct = product;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _currentProduct == null ? "Thêm Sản Phẩm Mới" : "Cập Nhật Sản Phẩm";
            this.Size = new Size(600, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            Label lblTitle = new Label { Text = this.Text, Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };
            this.Controls.Add(lblTitle);

            // Left Column
            this.Controls.Add(new Label { Text = "Mã Sản Phẩm *:", Location = new Point(20, 70), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtCode = new TextBox { Location = new Point(140, 68), Width = 150, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtCode);

            this.Controls.Add(new Label { Text = "Mã Vạch:", Location = new Point(20, 110), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtBarcode = new TextBox { Location = new Point(140, 108), Width = 150, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtBarcode);

            this.Controls.Add(new Label { Text = "Tên Sản Phẩm *:", Location = new Point(20, 150), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtName = new TextBox { Location = new Point(140, 148), Width = 400, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtName);

            this.Controls.Add(new Label { Text = "Tên Viết Tắt:", Location = new Point(20, 190), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtShortName = new TextBox { Location = new Point(140, 188), Width = 150, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtShortName);

            this.Controls.Add(new Label { Text = "Nhóm Hàng *:", Location = new Point(310, 190), AutoSize = true, Font = new Font("Segoe UI", 10) });
            cbCategory = new ComboBox { Location = new Point(410, 188), Width = 130, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cbCategory);

            this.Controls.Add(new Label { Text = "Đơn Vị Tính *:", Location = new Point(20, 230), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtUnit = new TextBox { Location = new Point(140, 228), Width = 150, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtUnit);

            this.Controls.Add(new Label { Text = "Tồn Tối Thiểu:", Location = new Point(310, 230), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtMinStock = new TextBox { Location = new Point(410, 228), Width = 130, Font = new Font("Segoe UI", 10), Text = "0" };
            this.Controls.Add(txtMinStock);

            // Pricing
            this.Controls.Add(new Label { Text = "Giá Nhập:", Location = new Point(20, 270), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtImportPrice = new TextBox { Location = new Point(140, 268), Width = 150, Font = new Font("Segoe UI", 10), Text = "0" };
            this.Controls.Add(txtImportPrice);

            this.Controls.Add(new Label { Text = "Giá Bán Lẻ *:", Location = new Point(20, 310), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtRetailPrice = new TextBox { Location = new Point(140, 308), Width = 150, Font = new Font("Segoe UI", 10), Text = "0", ForeColor = Color.Blue };
            this.Controls.Add(txtRetailPrice);

            this.Controls.Add(new Label { Text = "Giá Bán Sỉ:", Location = new Point(310, 310), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtWholesalePrice = new TextBox { Location = new Point(410, 308), Width = 130, Font = new Font("Segoe UI", 10), Text = "0" };
            this.Controls.Add(txtWholesalePrice);

            // Advanced properties
            chkHasExpiry = new CheckBox { Text = "Có Hạn Sử Dụng", Location = new Point(20, 350), AutoSize = true, Font = new Font("Segoe UI", 10) };
            chkHasExpiry.CheckedChanged += (s, e) => dtpExpiryDate.Enabled = chkHasExpiry.Checked;
            this.Controls.Add(chkHasExpiry);

            dtpExpiryDate = new DateTimePicker { Location = new Point(170, 348), Width = 120, Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short, Enabled = false };
            this.Controls.Add(dtpExpiryDate);

            this.Controls.Add(new Label { Text = "Vị Trí Kệ:", Location = new Point(20, 390), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtLocation = new TextBox { Location = new Point(140, 388), Width = 150, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtLocation);

            this.Controls.Add(new Label { Text = "Trạng Thái:", Location = new Point(310, 390), AutoSize = true, Font = new Font("Segoe UI", 10) });
            cbStatus = new ComboBox { Location = new Point(410, 388), Width = 130, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cbStatus.Items.AddRange(new string[] { "ACTIVE", "INACTIVE" });
            cbStatus.SelectedIndex = 0;
            this.Controls.Add(cbStatus);

            this.Controls.Add(new Label { Text = "Ghi Chú:", Location = new Point(20, 430), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtNotes = new TextBox { Location = new Point(140, 428), Width = 400, Height = 60, Font = new Font("Segoe UI", 10), Multiline = true };
            this.Controls.Add(txtNotes);

            // Buttons
            btnSave = new Button { Text = "CẬP NHẬT", Location = new Point(140, 520), Width = 150, Height = 45, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button { Text = "HỦY BỎ", Location = new Point(310, 520), Width = 150, Height = 45, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);
        }

        private void LoadData()
        {
            var categories = _categoryService.GetAllActive();
            cbCategory.DataSource = categories;
            cbCategory.DisplayMember = "Name";
            cbCategory.ValueMember = "Id";

            if (_currentProduct != null)
            {
                txtCode.Text = _currentProduct.Code;
                txtCode.ReadOnly = true; 
                txtBarcode.Text = _currentProduct.Barcode;
                txtName.Text = _currentProduct.Name;
                txtShortName.Text = _currentProduct.ShortName;
                cbCategory.SelectedValue = _currentProduct.CategoryId;
                txtUnit.Text = _currentProduct.Unit;
                txtImportPrice.Text = _currentProduct.ImportPrice.ToString("0");
                txtRetailPrice.Text = _currentProduct.RetailPrice.ToString("0");
                txtWholesalePrice.Text = _currentProduct.WholesalePrice.ToString("0");
                txtMinStock.Text = _currentProduct.MinStock.ToString("0");
                txtLocation.Text = _currentProduct.Location;
                txtNotes.Text = _currentProduct.Notes;
                cbStatus.SelectedItem = _currentProduct.Status;

                if (_currentProduct.ExpiryDate.HasValue)
                {
                    chkHasExpiry.Checked = true;
                    dtpExpiryDate.Value = _currentProduct.ExpiryDate.Value;
                }
            }
            else
            {
                // Auto-generate code and barcode for new product
                string timestamp = DateTime.Now.ToString("yyMMddHHmmss");
                txtCode.Text = "SP" + timestamp.Substring(4); // SP + HHmmss inside a day, or use something unique
                txtBarcode.Text = "893" + timestamp; // standard Vietnam EAN-13 format prefix
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtUnit.Text))
                    throw new Exception("Mã, Tên và Đơn vị tính không được để trống.");

                if (cbCategory.SelectedValue == null) throw new Exception("Vui lòng chọn Nhóm hàng.");

                Product p = _currentProduct ?? new Product();
                p.Code = txtCode.Text.Trim();
                p.Barcode = txtBarcode.Text.Trim();
                p.Name = txtName.Text.Trim();
                p.ShortName = txtShortName.Text.Trim();
                p.CategoryId = (int)cbCategory.SelectedValue;
                p.Unit = txtUnit.Text.Trim();
                p.ImportPrice = decimal.Parse(txtImportPrice.Text);
                p.RetailPrice = decimal.Parse(txtRetailPrice.Text);
                p.WholesalePrice = decimal.Parse(txtWholesalePrice.Text);
                p.MinStock = decimal.Parse(txtMinStock.Text);
                p.Location = txtLocation.Text.Trim();
                p.Status = cbStatus.SelectedItem.ToString();
                p.Notes = txtNotes.Text.Trim();

                if (chkHasExpiry.Checked) p.ExpiryDate = dtpExpiryDate.Value;
                else p.ExpiryDate = null;

                if (_currentProduct == null)
                {
                    p.StockQuantity = 0; // New products start at 0 stock, must use inbound or adjustment to add stock.
                    _productService.AddProduct(p);
                }
                else
                {
                    _productService.UpdateProduct(p);
                }

                IsSaved = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
