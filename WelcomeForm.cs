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
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void LoadPage(UserControl page, string title)
        {
            string role = AppSession.CurrentUser?.Role ?? "Super Admin";
            bool isStudent = string.Equals(role, "Student", StringComparison.OrdinalIgnoreCase);

            if (page is UC_Dashboard dashboard)
            {
                dashboard.IsReadOnly = isStudent;
                dashboard.ApplyPermissions();
            }
            else if (page is UC_Announcement announcement)
            {
                announcement.IsReadOnly = isStudent;
                announcement.ApplyPermissions();
            }
            else if (page is UC_Calendar calendar)
            {
                calendar.IsReadOnly = isStudent;
                calendar.ApplyPermissions();
            }

            LblPageTitle.Text = title;
            pnlContent.Controls.Clear();
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }

        public void OpenCalendarPage(bool openAddEvent = false)
        {
            LoadPage(new UC_Calendar(), "Event Calendar");

            if (openAddEvent)
            {
                UC_Calendar? calendar = FindCalendarControl(pnlContent);
                calendar?.ShowAddEventPanel();
            }
        }

        public void OpenCalendarAndEditEvent(Events ev)
        {
            OpenCalendarPage(openAddEvent: false);

            UC_Calendar? calendar = FindCalendarControl(pnlContent);
            calendar?.OpenEventEditor(ev);
        }

        private static UC_Calendar? FindCalendarControl(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is UC_Calendar match)
                    return match;

                UC_Calendar? childMatch = FindCalendarControl(ctrl);
                if (childMatch != null)
                    return childMatch;
            }

            return null;
        }

        public void OpenAnnouncementPage()
        {
            LoadPage(new UC_Announcement(), "Announcements");
        }

        private void WelcomeForm_Load(object sender, EventArgs e)
        {
            ApplyRolePermissions();
            string role = AppSession.CurrentUser?.Role ?? "Super Admin";
            LoadPage(new UC_Dashboard(), $"{role} Dashboard");
        }

        private void btnAnnouncement_Click(object sender, EventArgs e)
        {
            OpenAnnouncementPage();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            string role = AppSession.CurrentUser?.Role ?? "Super Admin";
            LoadPage(new UC_Dashboard(), $"{role} Dashboard");
        }

        private void btnCalendar_Click(object sender, EventArgs e)
        {
            LoadPage(new UC_Calendar(), "Event Calendar");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadPage(new UC_AdminAcc(), "Admin Accounts");
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void PanelSideBar_Paint(object sender, PaintEventArgs e) { }

        private void btnStudentAcc_Click(object sender, EventArgs e)
        {
            LoadPage(new UC_StudentAcc(), "Student Accounts");
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            LoadPage(new UC_History(), "History");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            using (LogOut dialog = new LogOut())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    string actorUser = AppSession.CurrentUser?.Username ?? "superadmin";
                    string actorRole = AppSession.CurrentUser?.Role ?? "Super Admin";
                    InsertHistoryLogToDb(actorUser, actorRole, "Logged out");
                    AppSession.Clear();

                    this.Close();
                }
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

        private void ApplyRolePermissions()
        {
            string role = AppSession.CurrentUser?.Role ?? "Student";
            lblWelcome.Text = $"Welcome, {role}";

            bool isSuperAdmin = string.Equals(role, "Super Admin", StringComparison.OrdinalIgnoreCase);
            bool isAdmin = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);

            btnAdminAcc.Visible = isSuperAdmin;
            btnStudentAcc.Visible = isSuperAdmin;
            btnHistory.Visible = isSuperAdmin || isAdmin;

            Control[] navButtons = { btnDashboard, btnAnnouncement, btnCalendar, btnAdminAcc, btnStudentAcc, btnHistory };
            int startY = btnDashboard.Top;
            int stepY = 55;

            int currentY = startY;
            foreach (Control btn in navButtons)
            {
                if (btn.Visible)
                {
                    btn.Top = currentY;
                    currentY += stepY;
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}