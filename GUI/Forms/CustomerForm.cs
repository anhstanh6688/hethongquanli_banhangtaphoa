using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class CustomerForm : Form
    {
        private CustomerService _service;
        private DataGridView gridData;
        private TextBox txtSearch;
        private Button btnSearch, btnAdd, btnEdit, btnDelete;

        public CustomerForm()
        {
            _service = new CustomerService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Khách Hàng";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            Panel topPanel = new Panel { Height = 60, Dock = DockStyle.Top, Padding = new Padding(10) };
            Label lblTitle = new Label { Text = "Danh Sách Khách Hàng", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 15) };
            txtSearch = new TextBox { Width = 250, Location = new Point(350, 18), Font = new Font("Segoe UI", 11) };
            
            btnSearch = new Button { Text = "Tìm kiếm", Location = new Point(610, 17), Width = 100, Height = 30, BackColor = Color.FromArgb(43, 87, 154), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => LoadData(txtSearch.Text);
            txtSearch.TextChanged += (s, e) => LoadData(txtSearch.Text); // Real-time search

            btnAdd = new Button { Text = "+ Thêm mới", Location = new Point(720, 17), Width = 100, Height = 30, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Button { Text = "Sửa", Location = new Point(830, 17), Width = 60, Height = 30, BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Button { Text = "Xóa", Location = new Point(900, 17), Width = 60, Height = 30, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(txtSearch);
            topPanel.Controls.Add(btnSearch);
            topPanel.Controls.Add(btnAdd);
            topPanel.Controls.Add(btnEdit);
            topPanel.Controls.Add(btnDelete);

            gridData = new DataGridView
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

            this.Controls.Add(gridData);
            this.Controls.Add(topPanel);

            LoadData("");
        }

        private void LoadData(string keyword)
        {
            gridData.DataSource = _service.Search(keyword);
            if (gridData.Columns.Count > 0)
            {
                gridData.Columns["Id"].Visible = false;
                gridData.Columns["IsActive"].Visible = false;
                gridData.Columns["Code"].HeaderText = "Mã KH";
                gridData.Columns["Name"].HeaderText = "Tên KH";
                gridData.Columns["Phone"].HeaderText = "SĐT";
                gridData.Columns["Address"].HeaderText = "Địa Chỉ";
                gridData.Columns["Type"].HeaderText = "Loại KH";
                gridData.Columns["Points"].HeaderText = "Điểm";
                gridData.Columns["TotalDebt"].HeaderText = "Công Nợ";
                gridData.Columns["TotalDebt"].DefaultCellStyle.Format = "N0";
                gridData.Columns["TotalDebt"].DefaultCellStyle.ForeColor = Color.Red;
                gridData.Columns["TotalSpent"].HeaderText = "Tổng Chi";
                gridData.Columns["TotalSpent"].DefaultCellStyle.Format = "N0";
                gridData.Columns["LastPurchaseDate"].HeaderText = "Ngày Mua Cuối";
                gridData.Columns["Notes"].HeaderText = "Ghi Chú";
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            CustomerAddEditForm frm = new CustomerAddEditForm();
            frm.ShowDialog();
            if (frm.IsSaved) LoadData(txtSearch.Text);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (gridData.SelectedRows.Count > 0)
            {
                Customer selected = (Customer)gridData.SelectedRows[0].DataBoundItem;
                CustomerAddEditForm frm = new CustomerAddEditForm(selected);
                frm.ShowDialog();
                if (frm.IsSaved) LoadData(txtSearch.Text);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một khách hàng để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (gridData.SelectedRows.Count > 0)
            {
                Customer selected = (Customer)gridData.SelectedRows[0].DataBoundItem;
                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa khách hàng {selected.Name}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        _service.DeleteCustomer(selected.Id);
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
                MessageBox.Show("Vui lòng chọn một khách hàng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
