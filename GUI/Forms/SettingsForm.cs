using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using GroceryStore.DAL.Helper;

namespace GroceryStore.GUI.Forms
{
    public class SettingsForm : Form
    {
        private DataGridView gridData;
        private Button btnSave;

        public SettingsForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Cài Đặt Hệ Thống";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(10) };
            Label lblTitle = new Label { Text = "Cài Đặt Các Tham Số Cấu Hình", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 20) };
            
            btnSave = new Button { Text = "Lưu Thay Đổi", Location = new Point(400, 20), Width = 150, Height = 35, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(btnSave);

            gridData = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowTemplate = { Height = 40 },
                ColumnHeadersHeight = 40,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(240, 240, 240) },
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10) }
            };

            this.Controls.Add(gridData);
            this.Controls.Add(topPanel);

            LoadData();
        }

        private void LoadData()
        {
            string query = "SELECT key_name, setting_value, description FROM settings";
            DataTable dt = DbHelper.ExecuteQuery(query);
            gridData.DataSource = dt;

            gridData.Columns["key_name"].HeaderText = "Mã Cấu Hình";
            gridData.Columns["key_name"].ReadOnly = true;
            
            gridData.Columns["setting_value"].HeaderText = "Giá Trị";
            
            gridData.Columns["description"].HeaderText = "Mô Tả";
            gridData.Columns["description"].ReadOnly = true;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            gridData.EndEdit();
            int successCount = 0;
            foreach (DataGridViewRow row in gridData.Rows)
            {
                if (row.Cells["key_name"].Value != null && row.Cells["setting_value"].Value != null)
                {
                    string key = row.Cells["key_name"].Value.ToString();
                    string val = row.Cells["setting_value"].Value.ToString();
                    
                    string query = "UPDATE settings SET setting_value = @val WHERE key_name = @key";
                    MySqlParameter[] parameters = {
                        new MySqlParameter("@val", val),
                        new MySqlParameter("@key", key)
                    };
                    if (DbHelper.ExecuteNonQuery(query, parameters) > 0)
                    {
                        successCount++;
                    }
                }
            }
            MessageBox.Show($"Đã lưu {successCount} cấu hình thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
        }
    }
}
