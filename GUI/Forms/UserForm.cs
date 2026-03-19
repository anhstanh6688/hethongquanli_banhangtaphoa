using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;
using GroceryStore.DTO;

namespace GroceryStore.GUI.Forms
{
    public class UserForm : Form
    {
        private UserService _service;
        private DataGridView gridData;
        
        private TextBox txtUsername, txtFullName, txtPassword;
        private ComboBox cboRole;
        private Button btnAdd, btnUpdate, btnToggleStatus, btnResetPass, btnClear;
        
        private User _selectedUser = null;

        public UserForm()
        {
            _service = new UserService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản Lý Người Dùng";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 246, 250);

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(10), BackColor = Color.White };
            Label lblTitle = new Label { Text = "Quản Lý Tài Khoản Nhân Viên", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 15) };
            topPanel.Controls.Add(lblTitle);

            // Detail Panel
            Panel detailPanel = new Panel { Dock = DockStyle.Right, Width = 350, Padding = new Padding(20), BackColor = Color.White };
            
            Label lblUser = new Label { Text = "Form Thông Tin", Font = new Font("Segoe UI", 14, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };
            
            Label l1 = new Label { Text = "Tên đăng nhập:", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(20, 70) };
            txtUsername = new TextBox { Location = new Point(20, 95), Width = 300, Font = new Font("Segoe UI", 12) };

            Label l2 = new Label { Text = "Mật khẩu (mới/reset):", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(20, 140) };
            txtPassword = new TextBox { Location = new Point(20, 165), Width = 300, Font = new Font("Segoe UI", 12), PasswordChar = '*' };

            Label l3 = new Label { Text = "Họ và tên:", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(20, 210) };
            txtFullName = new TextBox { Location = new Point(20, 235), Width = 300, Font = new Font("Segoe UI", 12) };

            Label l4 = new Label { Text = "Vai trò (Role):", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(20, 280) };
            cboRole = new ComboBox { Location = new Point(20, 305), Width = 300, Font = new Font("Segoe UI", 12), DropDownStyle = ComboBoxStyle.DropDownList };
            cboRole.DataSource = _service.GetRoles();
            cboRole.DisplayMember = "RoleName";
            cboRole.ValueMember = "Id";

            btnAdd = new Button { Text = "Thêm Mới", Location = new Point(20, 360), Width = 140, Height = 40, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button { Text = "Cập Nhật", Location = new Point(180, 360), Width = 140, Height = 40, BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Enabled = false };
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.Click += BtnUpdate_Click;

            btnResetPass = new Button { Text = "Đặt Lại Mật Khẩu", Location = new Point(20, 420), Width = 140, Height = 40, BackColor = Color.FromArgb(241, 196, 15), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Enabled = false };
            btnResetPass.FlatAppearance.BorderSize = 0;
            btnResetPass.Click += BtnResetPass_Click;

            btnToggleStatus = new Button { Text = "Khóa/Mở Khóa", Location = new Point(180, 420), Width = 140, Height = 40, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Enabled = false };
            btnToggleStatus.FlatAppearance.BorderSize = 0;
            btnToggleStatus.Click += BtnToggleStatus_Click;

            btnClear = new Button { Text = "Hủy Chọn (Làm Mới Form)", Location = new Point(20, 480), Width = 300, Height = 35, BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += BtnClear_Click;

            detailPanel.Controls.Add(lblUser);
            detailPanel.Controls.Add(l1);
            detailPanel.Controls.Add(txtUsername);
            detailPanel.Controls.Add(l2);
            detailPanel.Controls.Add(txtPassword);
            detailPanel.Controls.Add(l3);
            detailPanel.Controls.Add(txtFullName);
            detailPanel.Controls.Add(l4);
            detailPanel.Controls.Add(cboRole);
            detailPanel.Controls.Add(btnAdd);
            detailPanel.Controls.Add(btnUpdate);
            detailPanel.Controls.Add(btnResetPass);
            detailPanel.Controls.Add(btnToggleStatus);
            detailPanel.Controls.Add(btnClear);

            // Grid
            Panel gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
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
            gridData.SelectionChanged += GridData_SelectionChanged;
            gridData.CellFormatting += GridData_CellFormatting;

            gridPanel.Controls.Add(gridData);

            this.Controls.Add(gridPanel);
            this.Controls.Add(detailPanel);
            this.Controls.Add(topPanel);

            LoadData();
        }

        private void LoadData()
        {
            gridData.DataSource = _service.GetAllUsers();
            
            if (gridData.Columns.Contains("Id")) gridData.Columns["Id"].Visible = false;
            if (gridData.Columns.Contains("PasswordHash")) gridData.Columns["PasswordHash"].Visible = false;
            if (gridData.Columns.Contains("RoleId")) gridData.Columns["RoleId"].Visible = false;

            gridData.Columns["Username"].HeaderText = "Tên Đầu Nhập";
            gridData.Columns["FullName"].HeaderText = "Họ và Tên";
            gridData.Columns["IsActive"].HeaderText = "Trạng Thái";
        }

        private void GridData_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gridData.Columns[e.ColumnIndex].Name == "IsActive" && e.Value != null)
            {
                bool active = false;
                if (e.Value is bool)
                {
                    active = (bool)e.Value;
                }
                else if (e.Value is sbyte)
                {
                    active = ((sbyte)e.Value) != 0;
                }
                else if (e.Value is int)
                {
                    active = ((int)e.Value) != 0;
                }
                else
                {
                    Boolean.TryParse(e.Value.ToString(), out active);
                }

                if (active)
                {
                    // Due to cell type being boolean sometimes, setting value to string throws FormatException.
                    // Instead of overriding the value which causes DataError, we just color it.
                    e.CellStyle.ForeColor = Color.Green;
                }
                else
                {
                    e.CellStyle.ForeColor = Color.Red;
                }
            }
        }

        private void GridData_SelectionChanged(object sender, EventArgs e)
        {
            if (gridData.SelectedRows.Count > 0)
            {
                _selectedUser = (User)gridData.SelectedRows[0].DataBoundItem;
                txtUsername.Text = _selectedUser.Username;
                txtUsername.ReadOnly = true; 
                txtFullName.Text = _selectedUser.FullName;
                cboRole.SelectedValue = _selectedUser.RoleId;
                
                txtPassword.Text = ""; // Keep empty

                btnAdd.Enabled = false;
                btnUpdate.Enabled = true;
                btnResetPass.Enabled = true;

                btnToggleStatus.Enabled = (_selectedUser.Id != 1);
                btnToggleStatus.Text = _selectedUser.IsActive ? "Khóa TK" : "Mở Khóa TK";
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            _selectedUser = null;
            txtUsername.Text = "";
            txtUsername.ReadOnly = false;
            txtFullName.Text = "";
            txtPassword.Text = "";
            if (cboRole.Items.Count > 0) cboRole.SelectedIndex = 0;

            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnResetPass.Enabled = false;
            btnToggleStatus.Enabled = false;
            gridData.ClearSelection();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                User user = new User
                {
                    Username = txtUsername.Text,
                    FullName = txtFullName.Text,
                    RoleId = (int)cboRole.SelectedValue
                };
                if (_service.AddUser(user, txtPassword.Text))
                {
                    MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    BtnClear_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedUser != null)
            {
                try
                {
                    _selectedUser.FullName = txtFullName.Text;
                    _selectedUser.RoleId = (int)cboRole.SelectedValue;
                    if (_service.UpdateUser(_selectedUser))
                    {
                        MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnResetPass_Click(object sender, EventArgs e)
        {
            if (_selectedUser != null)
            {
                try
                {
                    if (_service.ResetPassword(_selectedUser.Id, txtPassword.Text))
                    {
                        MessageBox.Show("Đặt lại mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtPassword.Text = "";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnToggleStatus_Click(object sender, EventArgs e)
        {
            if (_selectedUser != null)
            {
                try
                {
                    bool newStatus = !_selectedUser.IsActive;
                    if (_service.SetUserStatus(_selectedUser.Id, newStatus))
                    {
                        MessageBox.Show(newStatus ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
