using EDP_FINAL_PROJECT.Models;
using EDP_FINAL_PROJECT.Session;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AppSession = EDP_FINAL_PROJECT.Session.Session;

namespace EDP_FINAL_PROJECT
{
    public partial class UC_Announcement : UserControl
    {
        private AnnouncementModel? _editingAnnouncement = null;

        public UC_Announcement()
        {
            InitializeComponent();
            pnlPostDrawer.Visible = false;
            this.VisibleChanged += UC_Announcement_VisibleChanged;
            UpdateLblAuthor();

            bool isStudent = string.Equals(AppSession.CurrentUser?.Role, "Student", StringComparison.OrdinalIgnoreCase);
            btnAddNewAnnouncement.Visible = !isStudent;

            LoadAnnouncements();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsReadOnly { get; set; }

        public void ApplyPermissions()
        {
            btnAddNewAnnouncement.Visible = !IsReadOnly;
            LoadAnnouncements();
        }

        private void UC_Announcement_Load(object sender, EventArgs e)
        {
            UpdateLblAuthor();
            LoadAnnouncements();
        }

        private void UC_Announcement_VisibleChanged(object? sender, EventArgs e)
        {
            if (this.Visible)
            {
                UpdateLblAuthor();
                LoadAnnouncements();
            }
        }

        private void lblAuthor_Click(object sender, EventArgs e)
        {
            UpdateLblAuthor();
        }

        private void UpdateLblAuthor()
        {
            string formattedDate = DateTime.Now.ToString("MMM d, yyyy");
            lblAuthor.Text = $"Posted by Super Admin • Today, {formattedDate}";
        }

        private void btnCloseNewAnn_Click(object sender, EventArgs e)
        {
            ResetAnnouncementForm();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ResetAnnouncementForm();
        }

        private void btnAddNewAnnouncement_Click_1(object sender, EventArgs e)
        {
            ResetAnnouncementForm();
            pnlPostDrawer.Visible = true;
            pnlPostDrawer.BringToFront();
            txtTitle.Focus();
        }

        private void ResetAnnouncementForm()
        {
            _editingAnnouncement = null;
            txtTitle.Clear();
            txtMessage.Clear();
            btnPostAnn.Text = "Post Announcement";
            pnlPostDrawer.Visible = false;
        }

        private void btnPostAnn_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string message = txtMessage.Text.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(message))
            {
                MessageBox.Show("Please enter both a title and a message.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_editingAnnouncement != null)
            {
                if (UpdateAnnouncementInDb(_editingAnnouncement.Id, title, message, DateTime.Now))
                {
                    MessageBox.Show("Announcement updated successfully.", "Updated",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAnnouncements();
                    ResetAnnouncementForm();
                }
            }
            else
            {
                if (InsertAnnouncementToDb(title, message, DateTime.Now))
                {
                    MessageBox.Show("Announcement posted successfully.", "Posted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAnnouncements();
                    ResetAnnouncementForm();
                }
            }
        }

        public void LoadAnnouncements()
        {
            flpAnnouncements.Controls.Clear();

            foreach (var item in FetchAnnouncementsFromDb())
            {
                string meta = item.DatePosted.ToString("MMM d, yyyy") + " • Super Admin";
                Panel card = CreateAnnouncementItem(item, meta);
                flpAnnouncements.Controls.Add(card);
            }
        }

        private List<AnnouncementModel> FetchAnnouncementsFromDb()
        {
            var list = new List<AnnouncementModel>();

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT id, title, message, date_posted
                                   FROM announcements
                                   ORDER BY date_posted DESC, id DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new AnnouncementModel
                            {
                                Id = reader.GetInt32("id"),
                                Title = reader.GetString("title"),
                                Message = reader.GetString("message"),
                                DatePosted = reader.GetDateTime("date_posted")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load announcements: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return list;
        }

        private bool InsertAnnouncementToDb(string title, string message, DateTime datePosted)
        {
            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"INSERT INTO announcements (title, message, date_posted)
                                   VALUES (@title, @message, @date_posted)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@message", message);
                        cmd.Parameters.AddWithValue("@date_posted", datePosted);
                        cmd.ExecuteNonQuery();
                    }
                }

                LogHistoryAction($"Posted announcement: {title}");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to post announcement: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool UpdateAnnouncementInDb(int id, string title, string message, DateTime datePosted)
        {
            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"UPDATE announcements
                                   SET title = @title,
                                       message = @message,
                                       date_posted = @date_posted
                                   WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@message", message);
                        cmd.Parameters.AddWithValue("@date_posted", datePosted);
                        cmd.ExecuteNonQuery();
                    }
                }

                LogHistoryAction($"Edited announcement: {title}");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update announcement: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool DeleteAnnouncementFromDb(int id, string title)
        {
            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"DELETE FROM announcements WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                LogHistoryAction($"Deleted announcement: {title}");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete announcement: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void LogHistoryAction(string action)
        {
            try
            {
                string username = AppSession.CurrentUser?.Username ?? "superadmin";
                string role = AppSession.CurrentUser?.Role ?? "Super Admin";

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
                MessageBox.Show("Failed to write history log: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateAnnouncementItem(AnnouncementModel item, string meta)
        {
            int cardWidth = Math.Max(300, flpAnnouncements.ClientSize.Width - 6);

            Panel card = new Panel
            {
                Width = cardWidth,
                Height = 96,
                BackColor = Color.FromArgb(242, 242, 236),
                Margin = new Padding(0, 0, 0, 12)
            };

            Label lblTitle = new Label
            {
                Text = item.Title,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 42, 35),
                Location = new Point(16, 12),
                AutoSize = true
            };

            Label lblMeta = new Label
            {
                Text = meta,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(100, 110, 102),
                Size = new Size(180, 20),
                Location = new Point(cardWidth - 196, 14),
                TextAlign = ContentAlignment.TopRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblPreview = new Label
            {
                Text = item.Message.Length > 80 ? item.Message.Substring(0, 80) + "..." : item.Message,
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                ForeColor = Color.FromArgb(65, 75, 68),
                Location = new Point(16, 38),
                Size = new Size(cardWidth - 32, 22),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            LinkLabel lblReadMore = new LinkLabel
            {
                Text = "Read more",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                LinkColor = Color.FromArgb(166, 98, 28),
                ActiveLinkColor = Color.FromArgb(130, 120, 30),
                Location = new Point(16, 66),
                AutoSize = true
            };

            lblReadMore.Click += (s, args) =>
            {
                MessageBox.Show(item.Message, item.Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblMeta);
            card.Controls.Add(lblPreview);
            card.Controls.Add(lblReadMore);

            if (!IsReadOnly)
            {
                Button btnEdit = new Button
                {
                    Text = "Edit",
                    Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                    Size = new Size(56, 24),
                    Location = new Point(cardWidth - 134, 62),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                btnEdit.Click += (s, args) =>
                {
                    _editingAnnouncement = item;
                    txtTitle.Text = item.Title;
                    txtMessage.Text = item.Message;
                    btnPostAnn.Text = "Save Changes";
                    pnlPostDrawer.Visible = true;
                    pnlPostDrawer.BringToFront();
                    txtTitle.Focus();
                };

                Button btnDelete = new Button
                {
                    Text = "Delete",
                    Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                    Size = new Size(62, 24),
                    Location = new Point(cardWidth - 72, 62),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                btnDelete.Click += (s, args) =>
                {
                    DialogResult confirm = MessageBox.Show(
                        $"Are you sure you want to delete \"{item.Title}\"?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes && DeleteAnnouncementFromDb(item.Id, item.Title))
                    {
                        LoadAnnouncements();
                    }
                };

                card.Controls.Add(btnEdit);
                card.Controls.Add(btnDelete);
            }

            return card;
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void pnlCard_Paint(object sender, PaintEventArgs e) { }
        private void flpAnnouncements_Paint(object sender, PaintEventArgs e) { }
        private void pnlPostDrawer_Paint(object sender, PaintEventArgs e) { }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}