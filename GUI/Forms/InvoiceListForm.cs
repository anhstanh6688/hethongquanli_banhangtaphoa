using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class InvoiceListForm : Form
    {
        private SaleService _service;
        private int _currentUserId; // Passed from Session

        private DataGridView gridInvoices;
        private DateTimePicker dtpFrom, dtpTo;
        private TextBox txtSearch;
        private Button btnSearch, btnViewDetail, btnCancelInvoice;

        public InvoiceListForm(int userId)
        {
            _service = new SaleService();
            _currentUserId = userId;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản Lý Hóa Đơn Bán";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(10) };

            Label lblTitle = new Label { Text = "Danh Sách Hóa Đơn", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 20) };
            
            Label lblFrom = new Label { Text = "Từ: ", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(230, 25) };
            dtpFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(265, 23), Width = 110, Font = new Font("Segoe UI", 10) };
            // Default to start of month
            dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            Label lblTo = new Label { Text = "Đến: ", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(390, 25) };
            dtpTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(435, 23), Width = 110, Font = new Font("Segoe UI", 10) };

            txtSearch = new TextBox { Width = 150, Location = new Point(560, 23), Font = new Font("Segoe UI", 10) };

            btnSearch = new Button { Text = "Lọc", Location = new Point(720, 22), Width = 70, Height = 28, BackColor = Color.FromArgb(43, 87, 154), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => LoadData();
            txtSearch.TextChanged += (s, e) => LoadData(); // Real-time search

            btnViewDetail = new Button { Text = "Xem Chi Tiết", Location = new Point(810, 22), Width = 110, Height = 28, BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnViewDetail.FlatAppearance.BorderSize = 0;
            btnViewDetail.Click += BtnViewDetail_Click;

            btnCancelInvoice = new Button { Text = "Hủy Hóa Đơn", Location = new Point(930, 22), Width = 110, Height = 28, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnCancelInvoice.FlatAppearance.BorderSize = 0;
            btnCancelInvoice.Click += BtnCancelInvoice_Click;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblFrom);
            topPanel.Controls.Add(dtpFrom);
            topPanel.Controls.Add(lblTo);
            topPanel.Controls.Add(dtpTo);
            topPanel.Controls.Add(txtSearch);
            topPanel.Controls.Add(btnSearch);
            topPanel.Controls.Add(btnViewDetail);
            topPanel.Controls.Add(btnCancelInvoice);

            gridInvoices = new DataGridView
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

            gridInvoices.CellFormatting += GridInvoices_CellFormatting;

            this.Controls.Add(gridInvoices);
            this.Controls.Add(topPanel);

            LoadData();
        }

        private void GridInvoices_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gridInvoices.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                if (status == "CANCELLED")
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Bold);
                }
                else if (status == "COMPLETED")
                {
                    e.CellStyle.ForeColor = Color.Green;
                }
            }
        }

        private void LoadData()
        {
            var invoices = _service.SearchInvoices(dtpFrom.Value, dtpTo.Value, txtSearch.Text);
            gridInvoices.DataSource = invoices;

            if (gridInvoices.Columns.Contains("Id")) gridInvoices.Columns["Id"].Visible = false;
            if (gridInvoices.Columns.Contains("UserId")) gridInvoices.Columns["UserId"].Visible = false;
            if (gridInvoices.Columns.Contains("CustomerId")) gridInvoices.Columns["CustomerId"].Visible = false;
            if (gridInvoices.Columns.Contains("Notes")) gridInvoices.Columns["Notes"].Visible = false;

            gridInvoices.Columns["Code"].HeaderText = "Mã HĐ";
            gridInvoices.Columns["InvoiceDate"].HeaderText = "Ngày Bán";
            gridInvoices.Columns["InvoiceDate"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            gridInvoices.Columns["UserName"].HeaderText = "Người Bán";
            gridInvoices.Columns["CustomerName"].HeaderText = "Khách Hàng";
            gridInvoices.Columns["TotalAmount"].HeaderText = "Tổng Tiền";
            gridInvoices.Columns["TotalAmount"].DefaultCellStyle.Format = "N0";
            gridInvoices.Columns["Discount"].HeaderText = "Giảm Giá";
            gridInvoices.Columns["PaidAmount"].HeaderText = "Đã Thanh Toán";
            gridInvoices.Columns["PaidAmount"].DefaultCellStyle.Format = "N0";
            gridInvoices.Columns["DebtAmount"].HeaderText = "Còn Nợ";
            gridInvoices.Columns["DebtAmount"].DefaultCellStyle.Format = "N0";
            gridInvoices.Columns["PaymentMethod"].HeaderText = "HTTT";
            gridInvoices.Columns["Status"].HeaderText = "Trạng Thái";
        }

        private void BtnViewDetail_Click(object sender, EventArgs e)
        {
            if (gridInvoices.SelectedRows.Count > 0)
            {
                SalesInvoice inv = (SalesInvoice)gridInvoices.SelectedRows[0].DataBoundItem;
                InvoiceDetailForm frm = new InvoiceDetailForm(inv);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để xem chi tiết.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCancelInvoice_Click(object sender, EventArgs e)
        {
            if (gridInvoices.SelectedRows.Count > 0)
            {
                SalesInvoice inv = (SalesInvoice)gridInvoices.SelectedRows[0].DataBoundItem;
                
                if (inv.Status == "CANCELLED")
                {
                    MessageBox.Show("Hóa đơn này đã bị hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (MessageBox.Show($"Bạn có chắc chắn muốn hủy hóa đơn {inv.Code} không? Các sản phẩm sẽ được trả lại kho và công nợ (nếu có) sẽ được hoán cải.", "Xác nhận hủy Hóa Đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        if (_service.CancelInvoice(inv.Id, _currentUserId))
                        {
                            MessageBox.Show("Hủy hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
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
                MessageBox.Show("Vui lòng chọn một hóa đơn để hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
