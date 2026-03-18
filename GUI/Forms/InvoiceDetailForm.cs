using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class InvoiceDetailForm : Form
    {
        private SaleService _service;
        private SalesInvoice _invoice;
        private DataGridView gridDetails;

        public InvoiceDetailForm(SalesInvoice invoice)
        {
            _service = new SaleService();
            _invoice = invoice;
            InitializeComponent();
            LoadDetails();
        }

        private void InitializeComponent()
        {
            this.Text = "Chi Tiết Hóa Đơn: " + _invoice.Code;
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(10) };

            Label lblTitle = new Label { Text = "HÓA ĐƠN: " + _invoice.Code, Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 10) };
            Label lblDate = new Label { Text = "Ngày: " + _invoice.InvoiceDate.ToString("dd/MM/yyyy HH:mm"), Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(10, 45) };
            Label lblCustomer = new Label { Text = "Khách Hàng: " + (string.IsNullOrEmpty(_invoice.CustomerName) ? "Khách Lẻ" : _invoice.CustomerName), Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(10, 70) };
            
            Label lblTotal = new Label { Text = "Tổng Tiền: " + _invoice.TotalAmount.ToString("N0") + "đ", Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true, Location = new Point(500, 10) };
            Label lblDiscount = new Label { Text = "Giảm Giá: " + _invoice.Discount.ToString("N0") + "đ", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(500, 35) };
            Label lblPaid = new Label { Text = "Đã Thanh Toán: " + _invoice.PaidAmount.ToString("N0") + "đ", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.Green, AutoSize = true, Location = new Point(500, 60) };

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblDate);
            topPanel.Controls.Add(lblCustomer);
            topPanel.Controls.Add(lblTotal);
            topPanel.Controls.Add(lblDiscount);
            topPanel.Controls.Add(lblPaid);

            gridDetails = new DataGridView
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

            this.Controls.Add(gridDetails);
            this.Controls.Add(topPanel);
        }

        private void LoadDetails()
        {
            var details = _service.GetInvoiceDetails(_invoice.Id);
            gridDetails.DataSource = details;

            if (gridDetails.Columns.Contains("Id")) gridDetails.Columns["Id"].Visible = false;
            if (gridDetails.Columns.Contains("InvoiceId")) gridDetails.Columns["InvoiceId"].Visible = false;
            if (gridDetails.Columns.Contains("ProductId")) gridDetails.Columns["ProductId"].Visible = false;

            gridDetails.Columns["ProductCode"].HeaderText = "Mã SP";
            gridDetails.Columns["ProductName"].HeaderText = "Tên Sản Phẩm";
            gridDetails.Columns["Unit"].HeaderText = "ĐVT";
            gridDetails.Columns["Quantity"].HeaderText = "Số Lượng";
            gridDetails.Columns["UnitPrice"].HeaderText = "Đơn Giá";
            gridDetails.Columns["Discount"].HeaderText = "Giảm Giá";
            gridDetails.Columns["TotalPrice"].HeaderText = "Thành Tiền";
        }
    }
}
