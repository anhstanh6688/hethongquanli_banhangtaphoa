using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class StockCheckHistoryForm : Form
    {
        private StockCheckService _service;
        private int _currentUserId;

        private DataGridView gridChecks;
        private DateTimePicker dtpFrom, dtpTo;
        private TextBox txtSearch;
        private Button btnSearch, btnViewDetail, btnAdd;

        public StockCheckHistoryForm(int userId)
        {
            _service = new StockCheckService();
            _currentUserId = userId;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Lịch Sử Kiểm Kê Kho";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(10) };

            Label lblTitle = new Label { Text = "Phiếu Kiểm Kê / Điều Chỉnh", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 20) };
            
            Label lblFrom = new Label { Text = "Từ: ", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(340, 25) };
            dtpFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(375, 23), Width = 110, Font = new Font("Segoe UI", 10) };
            dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            Label lblTo = new Label { Text = "Đến: ", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(500, 25) };
            dtpTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(545, 23), Width = 110, Font = new Font("Segoe UI", 10) };

            txtSearch = new TextBox { Width = 150, Location = new Point(670, 23), Font = new Font("Segoe UI", 10) };

            btnSearch = new Button { Text = "Lọc", Location = new Point(830, 22), Width = 70, Height = 28, BackColor = Color.FromArgb(43, 87, 154), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => LoadData();

            btnViewDetail = new Button { Text = "Xem Chi Tiết", Location = new Point(910, 22), Width = 110, Height = 28, BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnViewDetail.FlatAppearance.BorderSize = 0;
            btnViewDetail.Click += BtnViewDetail_Click;

            btnAdd = new Button { Text = "Tạo Phiếu Kiểm Kê", Location = new Point(1030, 22), Width = 140, Height = 28, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblFrom);
            topPanel.Controls.Add(dtpFrom);
            topPanel.Controls.Add(lblTo);
            topPanel.Controls.Add(dtpTo);
            topPanel.Controls.Add(txtSearch);
            topPanel.Controls.Add(btnSearch);
            topPanel.Controls.Add(btnViewDetail);
            topPanel.Controls.Add(btnAdd);

            gridChecks = new DataGridView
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

            this.Controls.Add(gridChecks);
            this.Controls.Add(topPanel);

            LoadData();
        }

        private void LoadData()
        {
            var checks = _service.Search(dtpFrom.Value, dtpTo.Value, txtSearch.Text);
            gridChecks.DataSource = checks;

            if (gridChecks.Columns.Contains("Id")) gridChecks.Columns["Id"].Visible = false;
            if (gridChecks.Columns.Contains("UserId")) gridChecks.Columns["UserId"].Visible = false;

            gridChecks.Columns["Code"].HeaderText = "Mã PKK";
            gridChecks.Columns["CheckDate"].HeaderText = "Ngày Kiểm Kê";
            gridChecks.Columns["CheckDate"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            gridChecks.Columns["UserName"].HeaderText = "Người Kiểm Kê";
            gridChecks.Columns["Notes"].HeaderText = "Ghi Chú";
            gridChecks.Columns["Status"].HeaderText = "Trạng Thái";
        }

        private void BtnViewDetail_Click(object sender, EventArgs e)
        {
            if (gridChecks.SelectedRows.Count > 0)
            {
                StockCheck check = (StockCheck)gridChecks.SelectedRows[0].DataBoundItem;
                
                // Construct a quick detail form
                Form frmDetail = new Form { Text = "Chi Tiết Phiếu Kiểm Kê: " + check.Code, Size = new Size(800, 500), StartPosition = FormStartPosition.CenterParent, BackColor = Color.White };
                
                DataGridView gridDetails = new DataGridView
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

                gridDetails.CellFormatting += (s, args) =>
                {
                    if (gridDetails.Columns[args.ColumnIndex].Name == "Difference" && args.Value != null)
                    {
                        decimal diff = Convert.ToDecimal(args.Value);
                        if (diff > 0) args.CellStyle.ForeColor = Color.Green;
                        else if (diff < 0) args.CellStyle.ForeColor = Color.Red;
                    }
                };

                gridDetails.DataSource = _service.GetDetails(check.Id);
                
                if (gridDetails.Columns.Contains("Id")) gridDetails.Columns["Id"].Visible = false;
                if (gridDetails.Columns.Contains("CheckId")) gridDetails.Columns["CheckId"].Visible = false;
                if (gridDetails.Columns.Contains("ProductId")) gridDetails.Columns["ProductId"].Visible = false;

                gridDetails.Columns["ProductCode"].HeaderText = "Mã SP";
                gridDetails.Columns["ProductName"].HeaderText = "Sản Phẩm";
                gridDetails.Columns["Unit"].HeaderText = "ĐVT";
                gridDetails.Columns["SystemQuantity"].HeaderText = "Tồn Kho (Hệ thống)";
                gridDetails.Columns["ActualQuantity"].HeaderText = "Tồn Kho (Thực tế)";
                gridDetails.Columns["Difference"].HeaderText = "Chênh Lệch";
                gridDetails.Columns["Notes"].HeaderText = "Ghi Chú SP";

                frmDetail.Controls.Add(gridDetails);
                frmDetail.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một phiếu kiểm kê để xem chi tiết.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            StockCheckAddForm frm = new StockCheckAddForm(_currentUserId);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
    }
}
