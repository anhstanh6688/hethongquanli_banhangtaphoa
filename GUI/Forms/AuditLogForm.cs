using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using GroceryStore.DAL.Helper;

namespace GroceryStore.GUI.Forms
{
    public class AuditLogForm : Form
    {
        private DataGridView gridData;
        private DateTimePicker dtpFrom, dtpTo;
        private TextBox txtSearch;
        private Button btnSearch;

        public AuditLogForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Nhật Ký Hệ Thống";
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(10) };
            
            Label lblTitle = new Label { Text = "Lịch Sử Thao Tác Hệ Thống", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 20) };
            
            Label lblFrom = new Label { Text = "Từ: ", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(340, 25) };
            dtpFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(375, 23), Width = 110, Font = new Font("Segoe UI", 10) };
            dtpFrom.Value = DateTime.Now.Date;

            Label lblTo = new Label { Text = "Đến: ", Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(500, 25) };
            dtpTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(545, 23), Width = 110, Font = new Font("Segoe UI", 10) };

            txtSearch = new TextBox { Width = 200, Location = new Point(670, 23), Font = new Font("Segoe UI", 10), PlaceholderText = "Người dùng, Hành động..." };

            btnSearch = new Button { Text = "Xem Nhật Ký", Location = new Point(880, 22), Width = 110, Height = 28, BackColor = Color.FromArgb(43, 87, 154), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => LoadData();
            txtSearch.TextChanged += (s, e) => LoadData(); // Real-time search

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblFrom);
            topPanel.Controls.Add(dtpFrom);
            topPanel.Controls.Add(lblTo);
            topPanel.Controls.Add(dtpTo);
            topPanel.Controls.Add(txtSearch);
            topPanel.Controls.Add(btnSearch);

            gridData = new DataGridView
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

            this.Controls.Add(gridData);
            this.Controls.Add(topPanel);

            LoadData();
        }

        private void LoadData()
        {
            string query = @"
                SELECT a.id, a.created_at, u.username, a.action, a.entity, a.entity_id, a.description
                FROM audit_logs a
                LEFT JOIN users u ON a.user_id = u.id
                WHERE a.created_at BETWEEN @from AND @to
            ";
            
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                query += " AND (u.username LIKE @kw OR a.action LIKE @kw OR a.description LIKE @kw)";
            }
            query += " ORDER BY a.created_at DESC";

            MySqlParameter[] parameters = {
                new MySqlParameter("@from", dtpFrom.Value.Date),
                new MySqlParameter("@to", dtpTo.Value.Date.AddDays(1).AddTicks(-1)),
                new MySqlParameter("@kw", $"%{txtSearch.Text}%")
            };

            DataTable dt = DbHelper.ExecuteQuery(query, parameters);
            gridData.DataSource = dt;

            if (gridData.Columns.Contains("id")) gridData.Columns["id"].Visible = false;
            
            if (gridData.Columns.Contains("created_at"))
            {
                gridData.Columns["created_at"].HeaderText = "Thời Gian";
                gridData.Columns["created_at"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            }
            if (gridData.Columns.Contains("username")) gridData.Columns["username"].HeaderText = "Tài Khoản";
            if (gridData.Columns.Contains("action")) gridData.Columns["action"].HeaderText = "Hành Động";
            if (gridData.Columns.Contains("entity")) gridData.Columns["entity"].HeaderText = "Đối Tượng";
            if (gridData.Columns.Contains("entity_id")) gridData.Columns["entity_id"].HeaderText = "ID Tham Chiếu";
            if (gridData.Columns.Contains("description")) gridData.Columns["description"].HeaderText = "Chi Tiết";
        }
    }
}
