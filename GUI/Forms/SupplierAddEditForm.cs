using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class SupplierAddEditForm : Form
    {
        private SupplierService _service;
        private Supplier _currentSupplier;

        private TextBox txtCode, txtName, txtPhone, txtAddress, txtContact, txtNotes;
        private Button btnSave, btnCancel;

        public bool IsSaved { get; private set; } = false;

        public SupplierAddEditForm(Supplier supplier = null)
        {
            _service = new SupplierService();
            _currentSupplier = supplier;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _currentSupplier == null ? "Thêm Nhà Cung Cấp Mới" : "Cập Nhật Thông Tin NCC";
            this.Size = new Size(500, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            Label lblTitle = new Label { Text = this.Text, Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };
            this.Controls.Add(lblTitle);

            this.Controls.Add(new Label { Text = "Mã NCC (Trống tự sinh):", Location = new Point(20, 70), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtCode = new TextBox { Location = new Point(180, 68), Width = 280, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtCode);

            this.Controls.Add(new Label { Text = "Tên Nhà CC *:", Location = new Point(20, 110), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtName = new TextBox { Location = new Point(180, 108), Width = 280, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtName);

            this.Controls.Add(new Label { Text = "Số Điện Thoại:", Location = new Point(20, 150), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtPhone = new TextBox { Location = new Point(180, 148), Width = 280, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtPhone);

            this.Controls.Add(new Label { Text = "Địa Chỉ:", Location = new Point(20, 190), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtAddress = new TextBox { Location = new Point(180, 188), Width = 280, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtAddress);

            this.Controls.Add(new Label { Text = "Người Liên Hệ:", Location = new Point(20, 230), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtContact = new TextBox { Location = new Point(180, 228), Width = 280, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(txtContact);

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
            if (_currentSupplier != null)
            {
                txtCode.Text = _currentSupplier.Code;
                txtCode.ReadOnly = true; 
                txtName.Text = _currentSupplier.Name;
                txtPhone.Text = _currentSupplier.Phone;
                txtAddress.Text = _currentSupplier.Address;
                txtContact.Text = _currentSupplier.ContactPerson;
                txtNotes.Text = _currentSupplier.Notes;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                    throw new Exception("Tên NCC không được để trống.");

                Supplier s = _currentSupplier ?? new Supplier();
                s.Code = txtCode.Text.Trim();
                s.Name = txtName.Text.Trim();
                s.Phone = txtPhone.Text.Trim();
                s.Address = txtAddress.Text.Trim();
                s.ContactPerson = txtContact.Text.Trim();
                s.Notes = txtNotes.Text.Trim();

                if (_currentSupplier == null)
                {
                    s.TotalDebt = 0;
                    _service.AddSupplier(s);
                }
                else
                {
                    _service.UpdateSupplier(s);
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
