using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class ExpenseForm : Form
    {
        private ExpenseService _service;
        private int _currentUserId;

        private DataGridView gridData;
        private DateTimePicker dtpFrom, dtpTo;
        private ComboBox cboType;
        private TextBox txtSearch, txtAmount, txtNotes;
        private RadioButton rbIncome, rbExpense;
        private Button btnSearch, btnAdd, btnDelete;

        public ExpenseForm(int userId)
        {
            _service = new ExpenseService();
            _currentUserId = userId;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản Lý Thu Chi Khác";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 246, 250);

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(10), BackColor = Color.White };
            
            Label lblTitle = new Label { Text = "Sổ Thu Chi Khác", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 10) };
            
            // Filter controls
            Label lblFrom = new Label { Text = "Từ: ", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(10, 60) };
            dtpFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(40, 58), Width = 110, Font = new Font("Segoe UI", 10) };
            dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            Label lblTo = new Label { Text = "Đến: ", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(160, 60) };
            dtpTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(200, 58), Width = 110, Font = new Font("Segoe UI", 10) };

            cboType = new ComboBox { Location = new Point(330, 58), Width = 120, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cboType.Items.AddRange(new string[] { "Tất Cả", "Thu Tiền", "Chi Tiền" });
            cboType.SelectedIndex = 0;

            txtSearch = new TextBox { Width = 200, Location = new Point(470, 58), Font = new Font("Segoe UI", 10) };
            txtSearch.PlaceholderText = "Từ khóa Ghi chú...";

            btnSearch = new Button { Text = "Lọc", Location = new Point(690, 56), Width = 80, Height = 28, BackColor = Color.FromArgb(43, 87, 154), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => LoadData();
            txtSearch.TextChanged += (s, e) => LoadData(); // Real-time search

            btnDelete = new Button { Text = "Xóa Chọn", Location = new Point(780, 56), Width = 100, Height = 28, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblFrom);
            topPanel.Controls.Add(dtpFrom);
            topPanel.Controls.Add(lblTo);
            topPanel.Controls.Add(dtpTo);
            topPanel.Controls.Add(cboType);
            topPanel.Controls.Add(txtSearch);
            topPanel.Controls.Add(btnSearch);
            topPanel.Controls.Add(btnDelete);

            // Add panel on the right
            Panel rightPanel = new Panel { Dock = DockStyle.Right, Width = 300, Padding = new Padding(10), BackColor = Color.White };
            
            Label lblAdd = new Label { Text = "Tạo Khoản Thu/Chi", Font = new Font("Segoe UI", 12, FontStyle.Bold), AutoSize = true, Location = new Point(10, 10) };
            
            Label lblType = new Label { Text = "Loại:", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(10, 50) };
            rbIncome = new RadioButton { Text = "Khoản Thu", Font = new Font("Segoe UI", 10), Location = new Point(10, 75), AutoSize = true, Checked = true };
            rbExpense = new RadioButton { Text = "Khoản Chi", Font = new Font("Segoe UI", 10), Location = new Point(120, 75), AutoSize = true };

            Label lblAmount = new Label { Text = "Số tiền (VNĐ):", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(10, 110) };
            txtAmount = new TextBox { Location = new Point(10, 135), Width = 260, Font = new Font("Segoe UI", 12) };

            Label lblNotes = new Label { Text = "Lý do / Ghi chú:", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(10, 170) };
            txtNotes = new TextBox { Location = new Point(10, 195), Width = 260, Height = 80, Multiline = true, Font = new Font("Segoe UI", 10) };

            btnAdd = new Button { Text = "Lưu Thu/Chi", Location = new Point(10, 290), Width = 260, Height = 40, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            rightPanel.Controls.Add(lblAdd);
            rightPanel.Controls.Add(lblType);
            rightPanel.Controls.Add(rbIncome);
            rightPanel.Controls.Add(rbExpense);
            rightPanel.Controls.Add(lblAmount);
            rightPanel.Controls.Add(txtAmount);
            rightPanel.Controls.Add(lblNotes);
            rightPanel.Controls.Add(txtNotes);
            rightPanel.Controls.Add(btnAdd);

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
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(240, 240, 240) },
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10) }
            };
            gridData.CellFormatting += GridData_CellFormatting;

            this.Controls.Add(gridData);
            this.Controls.Add(rightPanel);
            this.Controls.Add(topPanel);

            LoadData();
        }

        private void LoadData()
        {
            string typeFilter = "ALL";
            if (cboType.SelectedIndex == 1) typeFilter = "INCOME";
            else if (cboType.SelectedIndex == 2) typeFilter = "EXPENSE";

            var data = _service.Search(dtpFrom.Value, dtpTo.Value, typeFilter, txtSearch.Text);
            gridData.DataSource = data;

            if (gridData.Columns.Contains("Id")) gridData.Columns["Id"].Visible = false;
            if (gridData.Columns.Contains("UserId")) gridData.Columns["UserId"].Visible = false;

            gridData.Columns["TransactionDate"].HeaderText = "Ngày Giờ";
            gridData.Columns["TransactionDate"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            gridData.Columns["UserName"].HeaderText = "Thao Tác";
            gridData.Columns["Type"].HeaderText = "Loại Giao Dịch";
            gridData.Columns["Amount"].HeaderText = "Số Tiền (VNĐ)";
            gridData.Columns["Amount"].DefaultCellStyle.Format = "N0";
            gridData.Columns["Description"].HeaderText = "Lý Do / Ghi Chú";
        }

        private void GridData_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gridData.Columns[e.ColumnIndex].Name == "Type" && e.Value != null)
            {
                if (e.Value.ToString() == "INCOME") e.Value = "Khoản Thu";
                else if (e.Value.ToString() == "EXPENSE") e.Value = "Khoản Chi";
            }
            if (gridData.Columns[e.ColumnIndex].Name == "Amount" && e.Value != null)
            {
                DataGridViewRow row = gridData.Rows[e.RowIndex];
                if (row.Cells["Type"].Value != null && row.Cells["Type"].Value.ToString() == "INCOME" || row.Cells["Type"].Value.ToString() == "Khoản Thu")
                {
                    e.CellStyle.ForeColor = Color.Green;
                    e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Bold);
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                try
                {
                    string type = rbIncome.Checked ? "INCOME" : "EXPENSE";
                    if (_service.CreateExpense(_currentUserId, type, amount, txtNotes.Text))
                    {
                        MessageBox.Show("Thêm khoản " + (rbIncome.Checked ? "thu" : "chi") + " thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtAmount.Text = "";
                        txtNotes.Text = "";
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Số tiền không hợp lệ. Vui lòng nhập số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (gridData.SelectedRows.Count > 0)
            {
                ExpenseTransaction trans = (ExpenseTransaction)gridData.SelectedRows[0].DataBoundItem;
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa giao dịch thu/chi này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    if (_service.DeleteExpense(trans.Id))
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một giao dịch để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
