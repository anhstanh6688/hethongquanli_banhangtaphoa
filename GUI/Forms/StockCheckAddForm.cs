using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class StockCheckAddForm : Form
    {
        private StockCheckService _checkService;
        private ProductService _productService;
        private int _currentUserId;

        private DataGridView gridItems;
        private BindingList<StockCheckDetail> _cart;
        
        private TextBox txtSearchProd;
        private TextBox txtNotes;
        private Button btnSave;

        public StockCheckAddForm(int userId)
        {
            _checkService = new StockCheckService();
            _productService = new ProductService();
            _currentUserId = userId;
            _cart = new BindingList<StockCheckDetail>();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Tạo Phiếu Kiểm Kê / Điều Chỉnh";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(10) };
            
            Label lblSearch = new Label { Text = "Tìm SP (Mã/Tên/Barcode) và Enter:", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(10, 15) };
            txtSearchProd = new TextBox { Location = new Point(10, 40), Width = 300, Font = new Font("Segoe UI", 12) };
            txtSearchProd.KeyDown += TxtSearchProd_KeyDown;

            Label lblNotes = new Label { Text = "Ghi chú phiếu:", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(340, 15) };
            txtNotes = new TextBox { Location = new Point(340, 40), Width = 300, Font = new Font("Segoe UI", 12) };

            btnSave = new Button { Text = "Lưu Phiếu (Cập Nhật Kho)", Location = new Point(660, 38), Width = 200, Height = 35, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            Button btnLoadAll = new Button { Text = "Tải Toàn Bộ SP", Location = new Point(880, 38), Width = 100, Height = 35, BackColor = Color.FromArgb(43, 87, 154), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnLoadAll.FlatAppearance.BorderSize = 0;
            btnLoadAll.Click += BtnLoadAll_Click;

            topPanel.Controls.Add(lblSearch);
            topPanel.Controls.Add(txtSearchProd);
            topPanel.Controls.Add(lblNotes);
            topPanel.Controls.Add(txtNotes);
            topPanel.Controls.Add(btnSave);
            topPanel.Controls.Add(btnLoadAll);

            gridItems = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AutoGenerateColumns = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowTemplate = { Height = 40 },
                ColumnHeadersHeight = 40,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(240, 240, 240) },
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10) }
            };

            gridItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductCode", HeaderText = "Mã SP", ReadOnly = true, Width = 80 });
            gridItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên SP", ReadOnly = true, Width = 200 });
            gridItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Unit", HeaderText = "ĐVT", ReadOnly = true, Width = 60 });
            gridItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SystemQuantity", HeaderText = "Tồn Máy Theo Doi", ReadOnly = true, Width = 100, DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.Gray } });
            gridItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ActualQuantity", HeaderText = "Tồn Thực Tế", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.LightYellow, Font = new Font("Segoe UI", 10, FontStyle.Bold) } });
            gridItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Difference", HeaderText = "Chênh Lệch", ReadOnly = true, Width = 100 });
            gridItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Notes", HeaderText = "Lý Do", Width = 150 });
            
            DataGridViewButtonColumn btnRemove = new DataGridViewButtonColumn
            {
                HeaderText = "Xóa",
                Text = "X",
                UseColumnTextForButtonValue = true,
                Width = 50,
                FlatStyle = FlatStyle.Flat
            };
            btnRemove.DefaultCellStyle.ForeColor = Color.Red;
            gridItems.Columns.Add(btnRemove);

            gridItems.DataSource = _cart;
            gridItems.CellEndEdit += GridItems_CellEndEdit;
            gridItems.CellClick += GridItems_CellClick;
            gridItems.CellFormatting += GridItems_CellFormatting;

            this.Controls.Add(gridItems);
            this.Controls.Add(topPanel);
        }

        private void GridItems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gridItems.Columns[e.ColumnIndex].DataPropertyName == "Difference" && e.Value != null)
            {
                decimal diff = Convert.ToDecimal(e.Value);
                if (diff > 0) e.CellStyle.ForeColor = Color.Green;
                else if (diff < 0) e.CellStyle.ForeColor = Color.Red;
            }
        }

        private void BtnLoadAll_Click(object sender, EventArgs e)
        {
            if (_cart.Count > 0)
            {
                if (MessageBox.Show("Tải lại danh sách sẽ xóa các SP đang có trên lưới. Tiếp tục?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No) return;
            }
            
            _cart.Clear();
            var products = _productService.Search("");
            foreach (var p in products)
            {
                _cart.Add(new StockCheckDetail
                {
                    ProductId = p.Id,
                    ProductCode = p.Code,
                    ProductName = p.Name,
                    Unit = p.Unit,
                    SystemQuantity = p.StockQuantity,
                    ActualQuantity = p.StockQuantity,
                    Difference = 0,
                    Notes = ""
                });
            }
        }

        private void TxtSearchProd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtSearchProd.Text))
            {
                string kw = txtSearchProd.Text.Trim();
                var products = _productService.Search(kw);
                if (products != null && products.Count > 0)
                {
                    var p = products[0]; // Take first match
                    
                    if (_cart.Any(x => x.ProductId == p.Id))
                    {
                        MessageBox.Show("Sản phẩm đã có trong danh sách kiểm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        _cart.Add(new StockCheckDetail
                        {
                            ProductId = p.Id,
                            ProductCode = p.Code,
                            ProductName = p.Name,
                            Unit = p.Unit,
                            SystemQuantity = p.StockQuantity,
                            ActualQuantity = p.StockQuantity,
                            Difference = 0,
                            Notes = ""
                        });
                    }
                    txtSearchProd.Text = "";
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void GridItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var item = _cart[e.RowIndex];
                if (gridItems.Columns[e.ColumnIndex].DataPropertyName == "ActualQuantity")
                {
                    item.Difference = item.ActualQuantity - item.SystemQuantity;
                    gridItems.Refresh(); // Refresh formatting
                }
            }
        }

        private void GridItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && gridItems.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                _cart.RemoveAt(e.RowIndex);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm sản phẩm để kiểm kê/điều chỉnh.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn lưu phiếu kiểm kê này? Tồn kho hệ thống sẽ bị điều chỉnh thay đổi bằng với tồn thực tế bạn vừa nhập.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    string checkCode;
                    if (_checkService.CreateStockCheck(_currentUserId, txtNotes.Text, _cart.ToList(), out checkCode))
                    {
                        MessageBox.Show("Lưu phiếu thành công! Mã: " + checkCode, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
