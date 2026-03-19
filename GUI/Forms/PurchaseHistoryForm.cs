using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class PurchaseHistoryForm : Form
    {
        private PurchaseService _service;
        private int _currentUserId;

        private DataGridView gridOrders;
        private DateTimePicker dtpFrom, dtpTo;
        private TextBox txtSearch;
        private Button btnSearch, btnViewDetail, btnCancelOrder;

        public PurchaseHistoryForm(int userId)
        {
            _service = new PurchaseService();
            _currentUserId = userId;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Lịch Sử Nhập Hàng";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(10) };

            Label lblTitle = new Label { Text = "Phiếu Nhập Hàng", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 20) };
            
            Label lblFrom = new Label { Text = "Từ: ", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(230, 25) };
            dtpFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(265, 23), Width = 110, Font = new Font("Segoe UI", 10) };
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

            btnCancelOrder = new Button { Text = "Hủy Phiếu Nhập", Location = new Point(930, 22), Width = 130, Height = 28, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnCancelOrder.FlatAppearance.BorderSize = 0;
            btnCancelOrder.Click += BtnCancelOrder_Click;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblFrom);
            topPanel.Controls.Add(dtpFrom);
            topPanel.Controls.Add(lblTo);
            topPanel.Controls.Add(dtpTo);
            topPanel.Controls.Add(txtSearch);
            topPanel.Controls.Add(btnSearch);
            topPanel.Controls.Add(btnViewDetail);
            topPanel.Controls.Add(btnCancelOrder);

            gridOrders = new DataGridView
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

            gridOrders.CellFormatting += GridOrders_CellFormatting;

            this.Controls.Add(gridOrders);
            this.Controls.Add(topPanel);

            LoadData();
        }

        private void GridOrders_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gridOrders.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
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
            var orders = _service.SearchOrders(dtpFrom.Value, dtpTo.Value, txtSearch.Text);
            gridOrders.DataSource = orders;

            if (gridOrders.Columns.Contains("Id")) gridOrders.Columns["Id"].Visible = false;
            if (gridOrders.Columns.Contains("UserId")) gridOrders.Columns["UserId"].Visible = false;
            if (gridOrders.Columns.Contains("SupplierId")) gridOrders.Columns["SupplierId"].Visible = false;
            if (gridOrders.Columns.Contains("Notes")) gridOrders.Columns["Notes"].Visible = false;

            gridOrders.Columns["Code"].HeaderText = "Mã PN";
            gridOrders.Columns["OrderDate"].HeaderText = "Ngày Nhập";
            gridOrders.Columns["OrderDate"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            gridOrders.Columns["UserName"].HeaderText = "Người Nhập";
            gridOrders.Columns["SupplierName"].HeaderText = "Nhà Cung Cấp";
            gridOrders.Columns["TotalAmount"].HeaderText = "Tổng Tiền";
            gridOrders.Columns["TotalAmount"].DefaultCellStyle.Format = "N0";
            gridOrders.Columns["Discount"].HeaderText = "CK/Giảm (PN)";
            gridOrders.Columns["PaidAmount"].HeaderText = "Đã Thanh Toán";
            gridOrders.Columns["PaidAmount"].DefaultCellStyle.Format = "N0";
            gridOrders.Columns["DebtAmount"].HeaderText = "Còn Nợ NCC";
            gridOrders.Columns["DebtAmount"].DefaultCellStyle.Format = "N0";
            gridOrders.Columns["Status"].HeaderText = "Trạng Thái";
        }

        private void BtnViewDetail_Click(object sender, EventArgs e)
        {
            if (gridOrders.SelectedRows.Count > 0)
            {
                PurchaseOrder order = (PurchaseOrder)gridOrders.SelectedRows[0].DataBoundItem;
                PurchaseDetailForm frm = new PurchaseDetailForm(order);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một phiếu nhập để xem chi tiết.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCancelOrder_Click(object sender, EventArgs e)
        {
            if (gridOrders.SelectedRows.Count > 0)
            {
                PurchaseOrder order = (PurchaseOrder)gridOrders.SelectedRows[0].DataBoundItem;
                
                if (order.Status == "CANCELLED")
                {
                    MessageBox.Show("Phiếu nhập này đã bị hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (MessageBox.Show($"Bạn có chắc chắn muốn hủy phiếu nhập {order.Code} không? Tồn kho sẽ giảm tương ứng và công nợ (nếu có) sẽ được hoán cải.", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        if (_service.CancelOrder(order.Id, _currentUserId))
                        {
                            MessageBox.Show("Hủy phiếu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Vui lòng chọn một phiếu nhập để hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
