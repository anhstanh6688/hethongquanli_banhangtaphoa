using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class CustomerAddEditForm : Form
    {
        private CustomerService _service;
        private Customer _currentCustomer;

        private TextBox txtCode, txtName, txtPhone, txtAddress, txtNotes;
        private ComboBox cbType;
        private Button btnSave, btnCancel;

        public bool IsSaved { get; private set; } = false;

        public CustomerAddEditForm(Customer customer = null)
        {
            _service = new CustomerService();
            _currentCustomer = customer;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _currentCustomer == null ? "Thêm Khách Hàng Tương Tác Mới" : "Cập Nhật Thông Tin";
            this.Size = new Size(500, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            Label lblTitle = new Label { Text = this.Text, Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };
            this.Controls.Add(lblTitle);

            this.Controls.Add(new Label { Text = "Mã KH (Trống để tự sinh):", Location = new Point(20, 70), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtCode = new TextBox { Location = new Point(180, 68), Width = 280, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtCode);

            this.Controls.Add(new Label { Text = "Tên Khách Hàng *:", Location = new Point(20, 110), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtName = new TextBox { Location = new Point(180, 108), Width = 280, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtName);

            this.Controls.Add(new Label { Text = "Số Điện Thoại:", Location = new Point(20, 150), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtPhone = new TextBox { Location = new Point(180, 148), Width = 280, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtPhone);

            this.Controls.Add(new Label { Text = "Địa Chỉ:", Location = new Point(20, 190), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtAddress = new TextBox { Location = new Point(180, 188), Width = 280, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtAddress);

            this.Controls.Add(new Label { Text = "Loại Khách:", Location = new Point(20, 230), AutoSize = true, Font = new Font("Segoe UI", 10) });
            cbType = new ComboBox { Location = new Point(180, 228), Width = 280, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cbType.Items.AddRange(new string[] { "Thường", "VIP", "Đại lý" });
            cbType.SelectedIndex = 0;
            this.Controls.Add(cbType);

            this.Controls.Add(new Label { Text = "Ghi Chú:", Location = new Point(20, 270), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtNotes = new TextBox { Location = new Point(180, 268), Width = 280, Height = 60, Font = new Font("Segoe UI", 10), Multiline = true };
            this.Controls.Add(txtNotes);

            // Buttons
            btnSave = new Button { Text = "CẬP NHẬT", Location = new Point(180, 360), Width = 130, Height = 40, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button { Text = "HỦY BỎ", Location = new Point(330, 360), Width = 130, Height = 40, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);
        }

        private void LoadData()
        {
            if (_currentCustomer != null)
            {
                txtCode.Text = _currentCustomer.Code;
                txtCode.ReadOnly = true; 
                txtName.Text = _currentCustomer.Name;
                txtPhone.Text = _currentCustomer.Phone;
                txtAddress.Text = _currentCustomer.Address;
                cbType.SelectedItem = _currentCustomer.Type;
                txtNotes.Text = _currentCustomer.Notes;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                    throw new Exception("Tên không được để trống.");

                Customer c = _currentCustomer ?? new Customer();
                c.Code = txtCode.Text.Trim();
                c.Name = txtName.Text.Trim();
                c.Phone = txtPhone.Text.Trim();
                c.Address = txtAddress.Text.Trim();
                c.Type = cbType.SelectedItem.ToString();
                c.Notes = txtNotes.Text.Trim();

                if (_currentCustomer == null)
                {
                    c.Points = 0; c.TotalDebt = 0; c.TotalSpent = 0;
                    _service.AddCustomer(c);
                }
                else
                {
                    _service.UpdateCustomer(c);
                }

                IsSaved = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
