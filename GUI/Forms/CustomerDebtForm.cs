using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class CustomerDebtForm : Form
    {
        private CustomerService _service;
        private int _currentUserId;

        private DataGridView gridCustomers;
        private DataGridView gridLogs;
        
        private TextBox txtSearch;
        private Button btnSearch, btnPayDebt;

        public CustomerDebtForm(int userId)
        {
            _service = new CustomerService();
            _currentUserId = userId;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản Lý Công Nợ Khách Hàng";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 246, 250);

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(10), BackColor = Color.White };
            Label lblTitle = new Label { Text = "Công Nợ Khách Hàng", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 20) };
            
            txtSearch = new TextBox { Width = 250, Location = new Point(300, 25), Font = new Font("Segoe UI", 10) };
            btnSearch = new Button { Text = "Tìm Khách Hàng", Location = new Point(560, 23), Width = 120, Height = 28, BackColor = Color.FromArgb(43, 87, 154), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => LoadCustomers();
            txtSearch.TextChanged += (s, e) => LoadCustomers(); // Real-time search

            btnPayDebt = new Button { Text = "Thu Nợ Khách", Location = new Point(690, 23), Width = 120, Height = 28, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnPayDebt.FlatAppearance.BorderSize = 0;
            btnPayDebt.Click += BtnPayDebt_Click;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(txtSearch);
            topPanel.Controls.Add(btnSearch);
            topPanel.Controls.Add(btnPayDebt);

            SplitContainer splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 300,
                Margin = new Padding(10)
            };

            gridCustomers = CreateGrid();
            gridCustomers.SelectionChanged += GridCustomers_SelectionChanged;
            gridCustomers.CellFormatting += GridCustomers_CellFormatting;

            gridLogs = CreateGrid();
            gridLogs.CellFormatting += GridLogs_CellFormatting;

            Panel pnlTopHalf = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            Label lblCus = new Label { Text = "Danh Sách Khách Hàng Lẻ/Sỉ", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Top, Height = 25 };
            pnlTopHalf.Controls.Add(gridCustomers);
            pnlTopHalf.Controls.Add(lblCus);

            Panel pnlBotHalf = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            Label lblLog = new Label { Text = "Chi Tiết Biến Động Công Nợ (Khách Hàng Đang Chọn)", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Top, Height = 25 };
            pnlBotHalf.Controls.Add(gridLogs);
            pnlBotHalf.Controls.Add(lblLog);

            splitContainer.Panel1.Controls.Add(pnlTopHalf);
            splitContainer.Panel2.Controls.Add(pnlBotHalf);

            this.Controls.Add(splitContainer);
            this.Controls.Add(topPanel);

            LoadCustomers();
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
                RowTemplate = { Height = 40 },
                ColumnHeadersHeight = 40,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(240, 240, 240) },
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10) }
            };
        }

        private void GridCustomers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gridCustomers.Columns[e.ColumnIndex].Name == "TotalDebt" && e.Value != null)
            {
                decimal debt = Convert.ToDecimal(e.Value);
                if (debt > 0)
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Bold);
                }
            }
        }

        private void GridLogs_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gridLogs.Columns[e.ColumnIndex].Name == "AmountChanged" && e.Value != null)
            {
                decimal amount = Convert.ToDecimal(e.Value);
                e.CellStyle.ForeColor = amount > 0 ? Color.Red : Color.Green;
                e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Bold);
            }
        }

        private void LoadCustomers()
        {
            var data = _service.Search(txtSearch.Text);
            gridCustomers.DataSource = data;

            // hide columns
            string[] hides = { "Id", "Points", "TotalSpent", "LastPurchaseDate", "Notes", "IsActive" };
            foreach (var c in hides)
                if (gridCustomers.Columns.Contains(c)) gridCustomers.Columns[c].Visible = false;

            gridCustomers.Columns["Code"].HeaderText = "Mã KH";
            gridCustomers.Columns["Name"].HeaderText = "Tên Khách Hàng";
            gridCustomers.Columns["Phone"].HeaderText = "SĐT";
            gridCustomers.Columns["Address"].HeaderText = "Địa Chỉ";
            gridCustomers.Columns["Type"].HeaderText = "Loại";
            gridCustomers.Columns["TotalDebt"].HeaderText = "Đang Nợ (VNĐ)";
            gridCustomers.Columns["TotalDebt"].DefaultCellStyle.Format = "N0";
        }

        private void GridCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (gridCustomers.SelectedRows.Count > 0)
            {
                Customer cus = (Customer)gridCustomers.SelectedRows[0].DataBoundItem;
                LoadLogs(cus.Id);
            }
            else
            {
                gridLogs.DataSource = null;
            }
        }

        private void LoadLogs(int customerId)
        {
            var logs = _service.GetDebtLogs(customerId);
            gridLogs.DataSource = logs;

            if (gridLogs.Columns.Contains("Id")) gridLogs.Columns["Id"].Visible = false;
            if (gridLogs.Columns.Contains("CustomerId")) gridLogs.Columns["CustomerId"].Visible = false;
            
            gridLogs.Columns["ReferenceType"].HeaderText = "Nguồn";
            gridLogs.Columns["ReferenceId"].HeaderText = "Mã Tham Chiếu";
            gridLogs.Columns["Date"].HeaderText = "Thời Gian";
            gridLogs.Columns["Date"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            gridLogs.Columns["AmountChanged"].HeaderText = "Số Tiền (+Nợ, -Trả)";
            gridLogs.Columns["AmountChanged"].DefaultCellStyle.Format = "N0";
            gridLogs.Columns["RemainingDebt"].HeaderText = "Nợ Còn Lại";
            gridLogs.Columns["RemainingDebt"].DefaultCellStyle.Format = "N0";
            gridLogs.Columns["Notes"].HeaderText = "Ghi Chú";
        }

        private void BtnPayDebt_Click(object sender, EventArgs e)
        {
            if (gridCustomers.SelectedRows.Count > 0)
            {
                Customer cus = (Customer)gridCustomers.SelectedRows[0].DataBoundItem;
                if (cus.TotalDebt <= 0)
                {
                    MessageBox.Show("Khách hàng này hiện không có nợ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Show payment dialog
                string input = Microsoft.VisualBasic.Interaction.InputBox($"Nhập số tiền khách hàng {cus.Name} thanh toán (Tối đa {cus.TotalDebt:N0}đ):", "Thu Nợ", cus.TotalDebt.ToString("G0"));
                if (!string.IsNullOrWhiteSpace(input) && decimal.TryParse(input, out decimal payAmount))
                {
                    if (payAmount <= 0 || payAmount > cus.TotalDebt)
                    {
                        MessageBox.Show("Số tiền không hợp lệ. Vui lòng nhập số lớn hơn 0 và nhỏ hơn hoặc bằng số nợ hiện tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string notes = Microsoft.VisualBasic.Interaction.InputBox("Ghi chú thu nợ (tùy chọn):", "Ghi chú", "Khách trả nợ tiền mặt");

                    try
                    {
                        if (_service.CreateDebtPayment(cus.Id, payAmount, _currentUserId, notes))
                        {
                            MessageBox.Show("Thu nợ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadCustomers(); // refresh customer list and then logs
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn khách hàng để thu nợ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
