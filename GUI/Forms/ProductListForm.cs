using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class ProductListForm : Form
    {
        private ProductService _productService;
        private DataGridView gridProducts;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;

        public ProductListForm()
        {
            _productService = new ProductService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản Lý Sản Phẩm";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            Panel topPanel = new Panel
            {
                Height = 60,
                Dock = DockStyle.Top,
                Padding = new Padding(10)
            };

            Label lblTitle = new Label
            {
                Text = "Danh Sách Sản Phẩm",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 15)
            };

            txtSearch = new TextBox
            {
                Width = 250,
                Location = new Point(300, 18),
                Font = new Font("Segoe UI", 11)
            };

            btnSearch = new Button
            {
                Text = "Tìm kiếm",
                Location = new Point(560, 17),
                Width = 100,
                Height = 30,
                BackColor = Color.FromArgb(43, 87, 154),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += BtnSearch_Click;
            txtSearch.TextChanged += BtnSearch_Click; // Real-time search

            btnAdd = new Button
            {
                Text = "+ Thêm mới",
                Location = new Point(670, 17),
                Width = 120,
                Height = 30,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Button
            {
                Text = "Sửa",
                Location = new Point(800, 17),
                Width = 80,
                Height = 30,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Button
            {
                Text = "Xóa",
                Location = new Point(890, 17),
                Width = 80,
                Height = 30,
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(txtSearch);
            topPanel.Controls.Add(btnSearch);
            topPanel.Controls.Add(btnAdd);
            topPanel.Controls.Add(btnEdit);
            topPanel.Controls.Add(btnDelete);

            gridProducts = new DataGridView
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
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10), Padding = new Padding(5) },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(240, 240, 240) }
            };

            this.Controls.Add(gridProducts);
            this.Controls.Add(topPanel);

            LoadData();
        }

        private void LoadData(string keyword = "")
        {
            var products = _productService.Search(keyword);
            gridProducts.DataSource = products;

            if (gridProducts.Columns.Contains("Id")) gridProducts.Columns["Id"].Visible = false;
            if (gridProducts.Columns.Contains("CategoryId")) gridProducts.Columns["CategoryId"].Visible = false;
            if (gridProducts.Columns.Contains("ImagePath")) gridProducts.Columns["ImagePath"].Visible = false;
            
            gridProducts.Columns["Code"].HeaderText = "Mã SP";
            gridProducts.Columns["Barcode"].HeaderText = "Mã Vạch";
            gridProducts.Columns["Name"].HeaderText = "Tên Sản Phẩm";
            gridProducts.Columns["ShortName"].HeaderText = "Tên Ngắn";
            gridProducts.Columns["Unit"].HeaderText = "ĐVT";
            gridProducts.Columns["StockQuantity"].HeaderText = "Tồn Kho";
            gridProducts.Columns["RetailPrice"].HeaderText = "Giá Bán Lẻ";
            gridProducts.Columns["ImportPrice"].HeaderText = "Giá Nhập";
            gridProducts.Columns["Status"].HeaderText = "Trạng Thái";
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            ProductAddEditForm frm = new ProductAddEditForm();
            frm.ShowDialog();
            if (frm.IsSaved) LoadData(txtSearch.Text);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (gridProducts.SelectedRows.Count > 0)
            {
                Product selectedProduct = (Product)gridProducts.SelectedRows[0].DataBoundItem;
                ProductAddEditForm frm = new ProductAddEditForm(selectedProduct);
                frm.ShowDialog();
                if (frm.IsSaved) LoadData(txtSearch.Text);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (gridProducts.SelectedRows.Count > 0)
            {
                Product selectedProduct = (Product)gridProducts.SelectedRows[0].DataBoundItem;
                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa sản phẩm {selectedProduct.Name}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        _productService.DeleteProduct(selectedProduct.Id);
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData(txtSearch.Text);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
