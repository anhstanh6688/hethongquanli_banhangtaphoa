using System;
using System.Drawing;
using System.Windows.Forms;

namespace GroceryStore.GUI.Forms
{
    public class SystemAdminForm : Form
    {
        public SystemAdminForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Cấu Hình & Quản Trị Hệ Thống";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 246, 250);

            Label lblTitle = new Label { Text = "QUẢN TRỊ HỆ THỐNG", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };

            TabControl tabControl = new TabControl
            {
                Location = new Point(20, 60),
                Size = new Size(this.Width - 40, this.Height - 80),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 11)
            };

            TabPage tabUsers = new TabPage("Tài Khoản Nhân Viên") { BackColor = Color.White };
            TabPage tabConfig = new TabPage("Tham Số Hệ Thống") { BackColor = Color.White };
            TabPage tabAudit = new TabPage("Nhật Ký (Audit Log)") { BackColor = Color.White };

            // Embed forms
            UserForm frmUser = new UserForm { TopLevel = false, FormBorderStyle = FormBorderStyle.None, Dock = DockStyle.Fill };
            tabUsers.Controls.Add(frmUser);
            frmUser.Show();

            SettingsForm frmSettings = new SettingsForm { TopLevel = false, FormBorderStyle = FormBorderStyle.None, Dock = DockStyle.Fill };
            tabConfig.Controls.Add(frmSettings);
            frmSettings.Show();

            AuditLogForm frmAudit = new AuditLogForm { TopLevel = false, FormBorderStyle = FormBorderStyle.None, Dock = DockStyle.Fill };
            tabAudit.Controls.Add(frmAudit);
            frmAudit.Show();

            tabControl.TabPages.Add(tabUsers);
            tabControl.TabPages.Add(tabConfig);
            tabControl.TabPages.Add(tabAudit);

            this.Controls.Add(lblTitle);
            this.Controls.Add(tabControl);
        }
    }
}
