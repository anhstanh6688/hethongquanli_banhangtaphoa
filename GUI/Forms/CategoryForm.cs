using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class CategoryForm : Form
    {
        private CategoryService _service;
        private DataGridView gridData;
        private TextBox txtId, txtName, txtDesc;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;

        public CategoryForm()
        {
            _service = new CategoryService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Nhóm Hàng";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 246, 250);

            Label lblTitle = new Label { Text = "QUẢN LÝ NHÓM HÀNG", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };

            // Data Entry Panel
            Panel pnlEntry = new Panel { Location = new Point(20, 70), Width = 1000, Height = 100, BackColor = Color.White };
            pnlEntry.Padding = new Padding(10);

            Label lblId = new Label { Text = "ID:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtId = new TextBox { Location = new Point(60, 18), Width = 50, ReadOnly = true, Font = new Font("Segoe UI", 10), BackColor = Color.LightGray };

            Label lblName = new Label { Text = "Tên Nhóm:", Location = new Point(130, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtName = new TextBox { Location = new Point(210, 18), Width = 200, Font = new Font("Segoe UI", 10) };

            Label lblDesc = new Label { Text = "Mô Tả:", Location = new Point(440, 20), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtDesc = new TextBox { Location = new Point(500, 18), Width = 450, Font = new Font("Segoe UI", 10) };

            btnAdd = CreateButton("Thêm", 20, 60, Color.FromArgb(46, 204, 113));
            btnUpdate = CreateButton("Cập Nhật", 130, 60, Color.FromArgb(52, 152, 219));
            btnDelete = CreateButton("Xóa", 240, 60, Color.FromArgb(231, 76, 60));
            btnClear = CreateButton("Làm Mới", 350, 60, Color.Gray);

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearForm();

            pnlEntry.Controls.Add(lblId); pnlEntry.Controls.Add(txtId);
            pnlEntry.Controls.Add(lblName); pnlEntry.Controls.Add(txtName);
            pnlEntry.Controls.Add(lblDesc); pnlEntry.Controls.Add(txtDesc);
            pnlEntry.Controls.Add(btnAdd); pnlEntry.Controls.Add(btnUpdate);
            pnlEntry.Controls.Add(btnDelete); pnlEntry.Controls.Add(btnClear);

            // Grid Panel
            gridData = new DataGridView
            {
                Location = new Point(20, 190),
                Size = new Size(1000, this.Height - 210),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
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
            gridData.CellClick += GridData_CellClick;

            this.Controls.Add(lblTitle);
            this.Controls.Add(pnlEntry);
            this.Controls.Add(gridData);

            LoadData();
        }

        private Button CreateButton(string text, int x, int y, Color backColor)
        {
            Button btn = new Button { Text = text, Location = new Point(x, y), Width = 100, Height = 30, BackColor = backColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadData()
        {
            try
            {
                gridData.DataSource = _service.GetAllActive();
                if (gridData.Columns.Count > 0)
                {
                    gridData.Columns["Id"].HeaderText = "ID";
                    gridData.Columns["Id"].Width = 50;
                    gridData.Columns["Name"].HeaderText = "Tên Nhóm";
                    gridData.Columns["Description"].HeaderText = "Mô Tả";
                    gridData.Columns["IsActive"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GridData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = gridData.Rows[e.RowIndex];
                txtId.Text = row.Cells["Id"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtDesc.Text = row.Cells["Description"].Value?.ToString();
            }
        }

        private void ClearForm()
        {
            txtId.Clear();
            txtName.Clear();
            txtDesc.Clear();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Category cat = new Category { Name = txtName.Text, Description = txtDesc.Text };
                if (_service.AddCategory(cat))
                {
                    MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearForm();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text)) throw new Exception("Vui lòng chọn nhóm hàng để cập nhật.");
                Category cat = new Category { Id = int.Parse(txtId.Text), Name = txtName.Text, Description = txtDesc.Text };
                if (_service.UpdateCategory(cat))
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearForm();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text)) throw new Exception("Vui lòng chọn nhóm hàng để xóa.");
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhóm hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (_service.DeleteCategory(int.Parse(txtId.Text)))
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearForm();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
