using EDP_FINAL_PROJECT.Session;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AppSession = EDP_FINAL_PROJECT.Session.Session;

namespace EDP_FINAL_PROJECT
{
    public partial class UC_AdminAcc : UserControl
    {
        public UC_AdminAcc()
        {
            InitializeComponent();
            pnlAddAdminDrawer.Visible = false;
            cbAdminRole.Items.Clear();
            cbAdminRole.Items.AddRange(new object[] { "Admin", "Super Admin" });
            cbAdminRole.SelectedIndex = 0;
            LoadAdmins();
        }

        private List<SessionUser> FetchAdminsFromDb()
        {
            var list = new List<SessionUser>();

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT full_name, username, role, created_by, date_added
                                   FROM users
                                   WHERE role IN ('Admin', 'Super Admin')
                                   ORDER BY date_added DESC, id DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new SessionUser
                            {
                                FullName = reader.GetString("full_name"),
                                Username = reader.GetString("username"),
                                Role = reader.GetString("role"),
                                CreatedBy = reader.IsDBNull(reader.GetOrdinal("created_by"))
                                    ? ""
                                    : reader.GetString("created_by"),
                                DateAdded = reader.IsDBNull(reader.GetOrdinal("date_added"))
                                    ? DateTime.Now
                                    : reader.GetDateTime("date_added")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load admin accounts: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return list;
        }

        private bool InsertAdminToDb(string fullName, string username, string password, string role, string createdBy, DateTime dateAdded)
        {
            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"INSERT INTO users (full_name, username, password, role, created_by, date_added)
                                   VALUES (@full_name, @username, @password, @role, @created_by, @date_added)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@full_name", fullName);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);
                        cmd.Parameters.AddWithValue("@role", role);
                        cmd.Parameters.AddWithValue("@created_by", createdBy);
                        cmd.Parameters.AddWithValue("@date_added", dateAdded);
                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error while creating admin account: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void InsertHistoryLogToDb(string username, string role, string action)
        {
            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"INSERT INTO history_logs (timestamp, username, role, action)
                                   VALUES (@timestamp, @username, @role, @action)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@timestamp", DateTime.Now);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@role", role);
                        cmd.Parameters.AddWithValue("@action", action);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error while saving history log: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddAdminRow(string fullName, string username, string role, string dateAdded)
        {
            int rowWidth = Math.Max(750, flpAdminList.ClientSize.Width - 6);

            Panel row = new Panel
            {
                Width = rowWidth,
                Height = 64,
                BackColor = Color.White,
                Margin = new Padding(0)
            };

            row.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.FromArgb(232, 236, 233), 1))
                {
                    e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
                }
            };

            Label lblName = new Label
            {
                Text = fullName,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 35),
                Location = new Point(18, 12),
                AutoSize = true
            };

            Label lblUser = new Label
            {
                Text = username,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(120, 130, 124),
                Location = new Point(18, 33),
                AutoSize = true
            };

            int badgeWidth = 72;
            int roleCenterX = 426;

            Label lblRole = new Label
            {
                Text = role,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(145, 92, 22),
                Location = new Point(roleCenterX - (badgeWidth / 2), 21),
                Size = new Size(badgeWidth, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblDate = new Label
            {
                Text = dateAdded,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(65, 75, 68),
                Location = new Point(688, 22),
                AutoSize = true
            };

            row.Controls.Add(lblName);
            row.Controls.Add(lblUser);
            row.Controls.Add(lblRole);
            row.Controls.Add(lblDate);

            flpAdminList.Controls.Add(row);
        }

        private void LoadAdmins()
        {
            flpAdminList.Controls.Clear();

            var admins = FetchAdminsFromDb();

            foreach (var admin in admins)
            {
                string dateText = admin.DateAdded.ToString("MMM d, yyyy");
                AddAdminRow(admin.FullName, admin.Username, admin.Role, dateText);
            }

            lblAdminAcc.Text = $"Admin accounts ({flpAdminList.Controls.Count})";
        }

        private void OpenDrawer()
        {
            ClearDrawerFields();
            pnlAddAdminDrawer.Visible = true;
            pnlAddAdminDrawer.BringToFront();
            txtAdminname.Focus();
        }

        private void btnAddAdmin_Click(object sender, EventArgs e)
        {
            OpenDrawer();
        }

        private void CloseDrawer()
        {
            pnlAddAdminDrawer.Visible = false;
            ClearDrawerFields();
        }

        private void ClearDrawerFields()
        {
            txtAdminname.Clear();
            txtAdminUsername.Clear();
            txtAdminPassword.Clear();
            if (cbAdminRole.Items.Count > 0)
            {
                cbAdminRole.SelectedIndex = 0;
            }
        }

        private void btnx_Click(object sender, EventArgs e)
        {
            CloseDrawer();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CloseDrawer();
        }

        private void btnCreateAcc_Click_1(object sender, EventArgs e)
        {
            string fullName = txtAdminname.Text.Trim();
            string username = txtAdminUsername.Text.Trim();
            string password = txtAdminPassword.Text;
            string role = cbAdminRole.SelectedItem?.ToString() ?? "Admin";

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Please enter a full name.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdminname.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter a username.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdminUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter a password.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdminPassword.Focus();
                return;
            }

            string actorUser = AppSession.CurrentUser?.Username ?? "superadmin";
            string actorRole = AppSession.CurrentUser?.Role ?? "Super Admin";
            DateTime now = DateTime.Now;

            if (InsertAdminToDb(fullName, username, password, role, actorUser, now))
            {
                InsertHistoryLogToDb(actorUser, actorRole, $"Created {role} account: {username}");
                LoadAdmins();
                CloseDrawer();
            }
        }

        private void pnlAdminAcc_Paint(object sender, PaintEventArgs e) { }
        private void lblAcc_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void lblRole_Click(object sender, EventArgs e) { }
        private void txtAdminname_TextChanged(object sender, EventArgs e) { }
        private void pnlHeaderAdAcc_Paint(object sender, PaintEventArgs e) { }

        private void lblAdminAcc_Click(object sender, EventArgs e)
        {

        }
    }
}