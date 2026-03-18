using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class PurchaseDetailForm : Form
    {
        private PurchaseService _service;
        private PurchaseOrder _order;
        private DataGridView gridDetails;

        public PurchaseDetailForm(PurchaseOrder order)
        {
            _service = new PurchaseService();
            _order = order;
            InitializeComponent();
            LoadDetails();
        }

        private void InitializeComponent()
        {
            this.Text = "Chi Tiết Phiếu Nhập: " + _order.Code;
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(10) };

            Label lblTitle = new Label { Text = "PHIẾU NHẬP: " + _order.Code, Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 10) };
            Label lblDate = new Label { Text = "Ngày: " + _order.OrderDate.ToString("dd/MM/yyyy HH:mm"), Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(10, 45) };
            Label lblSupplier = new Label { Text = "Nhà CC: " + _order.SupplierName, Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(10, 70) };
            
            Label lblTotal = new Label { Text = "Tổng Tiền: " + _order.TotalAmount.ToString("N0") + "đ", Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true, Location = new Point(500, 10) };
            Label lblPaid = new Label { Text = "Đã Thanh Toán: " + _order.PaidAmount.ToString("N0") + "đ", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.Green, AutoSize = true, Location = new Point(500, 35) };
            Label lblDebt = new Label { Text = "Nợ Lại: " + _order.DebtAmount.ToString("N0") + "đ", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.Red, AutoSize = true, Location = new Point(500, 60) };

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblDate);
            topPanel.Controls.Add(lblSupplier);
            topPanel.Controls.Add(lblTotal);
            topPanel.Controls.Add(lblPaid);
            topPanel.Controls.Add(lblDebt);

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
            var details = _service.GetOrderDetails(_order.Id);
            gridDetails.DataSource = details;

            if (gridDetails.Columns.Contains("Id")) gridDetails.Columns["Id"].Visible = false;
            if (gridDetails.Columns.Contains("PurchaseOrderId")) gridDetails.Columns["PurchaseOrderId"].Visible = false;
            if (gridDetails.Columns.Contains("ProductId")) gridDetails.Columns["ProductId"].Visible = false;

            gridDetails.Columns["ProductCode"].HeaderText = "Mã SP";
            gridDetails.Columns["ProductName"].HeaderText = "Tên Sản Phẩm";
            gridDetails.Columns["Unit"].HeaderText = "ĐVT";
            gridDetails.Columns["Quantity"].HeaderText = "Số Lượng";
            gridDetails.Columns["ImportPrice"].HeaderText = "Giá Nhập";
            gridDetails.Columns["ImportPrice"].DefaultCellStyle.Format = "N0";
            gridDetails.Columns["TotalPrice"].HeaderText = "Thành Tiền";
            gridDetails.Columns["TotalPrice"].DefaultCellStyle.Format = "N0";
        }
    }
}
