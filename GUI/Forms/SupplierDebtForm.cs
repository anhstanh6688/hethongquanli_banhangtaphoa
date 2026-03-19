using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class SupplierDebtForm : Form
    {
        private SupplierService _service;
        private int _currentUserId;

        private DataGridView gridSuppliers;
        private DataGridView gridLogs;
        
        private TextBox txtSearch;
        private Button btnSearch, btnPayDebt;

        public SupplierDebtForm(int userId)
        {
            _service = new SupplierService();
            _currentUserId = userId;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản Lý Công Nợ Nhà Cung Cấp";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 246, 250);

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(10), BackColor = Color.White };
            Label lblTitle = new Label { Text = "Công Nợ Nhà Cung Cấp", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 20) };
            
            txtSearch = new TextBox { Width = 250, Location = new Point(330, 25), Font = new Font("Segoe UI", 10) };
            btnSearch = new Button { Text = "Tìm Nhà CC", Location = new Point(590, 23), Width = 120, Height = 28, BackColor = Color.FromArgb(43, 87, 154), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => LoadSuppliers();
            txtSearch.TextChanged += (s, e) => LoadSuppliers(); // Real-time search

            btnPayDebt = new Button { Text = "Trả Nợ NCC", Location = new Point(720, 23), Width = 120, Height = 28, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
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

            gridSuppliers = CreateGrid();
            gridSuppliers.SelectionChanged += GridSuppliers_SelectionChanged;
            gridSuppliers.CellFormatting += GridSuppliers_CellFormatting;

            gridLogs = CreateGrid();
            gridLogs.CellFormatting += GridLogs_CellFormatting;

            Panel pnlTopHalf = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            Label lblSup = new Label { Text = "Danh Sách Nhà Cung Cấp", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Top, Height = 25 };
            pnlTopHalf.Controls.Add(gridSuppliers);
            pnlTopHalf.Controls.Add(lblSup);

            Panel pnlBotHalf = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            Label lblLog = new Label { Text = "Chi Tiết Biến Động Công Nợ (Nhà CC Đang Chọn)", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Top, Height = 25 };
            pnlBotHalf.Controls.Add(gridLogs);
            pnlBotHalf.Controls.Add(lblLog);

            splitContainer.Panel1.Controls.Add(pnlTopHalf);
            splitContainer.Panel2.Controls.Add(pnlBotHalf);

            this.Controls.Add(splitContainer);
            this.Controls.Add(topPanel);

            LoadSuppliers();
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

        private void GridSuppliers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gridSuppliers.Columns[e.ColumnIndex].Name == "TotalDebt" && e.Value != null)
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

        private void LoadSuppliers()
        {
            var data = _service.Search(txtSearch.Text);
            gridSuppliers.DataSource = data;

            // hide columns
            string[] hides = { "Id", "Notes", "IsActive" };
            foreach (var c in hides)
                if (gridSuppliers.Columns.Contains(c)) gridSuppliers.Columns[c].Visible = false;

            gridSuppliers.Columns["Code"].HeaderText = "Mã NCC";
            gridSuppliers.Columns["Name"].HeaderText = "Tên Nhà Cung Cấp";
            gridSuppliers.Columns["Phone"].HeaderText = "SĐT";
            gridSuppliers.Columns["Address"].HeaderText = "Địa Chỉ";
            gridSuppliers.Columns["ContactPerson"].HeaderText = "Người Liên Hệ";
            gridSuppliers.Columns["TotalDebt"].HeaderText = "Đang Nợ (VNĐ)";
            gridSuppliers.Columns["TotalDebt"].DefaultCellStyle.Format = "N0";
        }

        private void GridSuppliers_SelectionChanged(object sender, EventArgs e)
        {
            if (gridSuppliers.SelectedRows.Count > 0)
            {
                Supplier sup = (Supplier)gridSuppliers.SelectedRows[0].DataBoundItem;
                LoadLogs(sup.Id);
            }
            else
            {
                gridLogs.DataSource = null;
            }
        }

        private void LoadLogs(int supplierId)
        {
            var logs = _service.GetDebtLogs(supplierId);
            gridLogs.DataSource = logs;

            if (gridLogs.Columns.Contains("Id")) gridLogs.Columns["Id"].Visible = false;
            if (gridLogs.Columns.Contains("SupplierId")) gridLogs.Columns["SupplierId"].Visible = false;
            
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
            if (gridSuppliers.SelectedRows.Count > 0)
            {
                Supplier sup = (Supplier)gridSuppliers.SelectedRows[0].DataBoundItem;
                if (sup.TotalDebt <= 0)
                {
                    MessageBox.Show("Cửa hàng hiện không nợ nhà cung cấp này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Show payment dialog
                string input = Microsoft.VisualBasic.Interaction.InputBox($"Nhập số tiền trả nợ cho {sup.Name} (Tối đa {sup.TotalDebt:N0}đ):", "Trả Nợ NCC", sup.TotalDebt.ToString("G0"));
                if (!string.IsNullOrWhiteSpace(input) && decimal.TryParse(input, out decimal payAmount))
                {
                    if (payAmount <= 0 || payAmount > sup.TotalDebt)
                    {
                        MessageBox.Show("Số tiền không hợp lệ. Vui lòng nhập số lớn hơn 0 và nhỏ hơn hoặc bằng số nợ hiện tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string notes = Microsoft.VisualBasic.Interaction.InputBox("Ghi chú trả nợ (tùy chọn):", "Ghi chú", "Chuyển khoản / Tiền mặt trả nợ");

                    try
                    {
                        if (_service.CreateDebtPayment(sup.Id, payAmount, _currentUserId, notes))
                        {
                            MessageBox.Show("Trả nợ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadSuppliers(); // refresh supplier list and then logs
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
                MessageBox.Show("Vui lòng chọn nhà cung cấp để trả nợ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
