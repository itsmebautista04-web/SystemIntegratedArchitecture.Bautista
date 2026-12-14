using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EDP_FINAL_PROJECT.Models;
using EDP_FINAL_PROJECT.Session;
using MySqlConnector;
using AppSession = EDP_FINAL_PROJECT.Session.Session;

namespace EDP_FINAL_PROJECT
{
    public partial class UC_Dashboard : UserControl
    {
        private DateTime currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        public event Action<Events>? EventSelectedForEdit;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsReadOnly { get; set; }

        public void ApplyPermissions()
        {
            string role = AppSession.CurrentUser?.Role ?? "Super Admin";
            bool isAdminOrSuperAdmin =
                string.Equals(role, "Super Admin", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);

            btnAddEvent.Visible = !IsReadOnly;
            pnlHistory.Visible = isAdminOrSuperAdmin;
            RenderCalendar();
        }

        public UC_Dashboard()
        {
            InitializeComponent();
            SetMonth(currentMonth);
            LoadDashboardAnnouncements();
            LoadDashboardHistory();
        }

        private void UC_Dashboard_VisibleChanged(object? sender, EventArgs e)
        {
            if (this.Visible)
            {
                RenderCalendar();
                LoadDashboardAnnouncements();
                LoadDashboardHistory();
            }
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardAnnouncements();
        }

        private void lblMonthYear_Click(object sender, EventArgs e)
        {
            SetMonth(DateTime.Now);
        }

        private void btnPrevMonth_Click(object sender, EventArgs e)
        {
            SetMonth(currentMonth.AddMonths(-1));
        }

        private void btnNextMonth_Click(object sender, EventArgs e)
        {
            SetMonth(currentMonth.AddMonths(1));
        }

        private void SetMonth(DateTime newMonth)
        {
            currentMonth = new DateTime(newMonth.Year, newMonth.Month, 1);
            lblMonthYear.Text = currentMonth.ToString("MMMM d, yyyy");
            RenderCalendar();
        }

        private void RenderCalendar()
        {
            lblMonthYear.Text = currentMonth.ToString("MMMM d, yyyy");
            tblCalendar.Controls.Clear();

            int startDayOfWeek = (int)currentMonth.DayOfWeek;
            int daysInMonth = DateTime.DaysInMonth(currentMonth.Year, currentMonth.Month);

            for (int cell = 0; cell < 42; cell++)
            {
                bool inCurrentMonthDay = cell >= startDayOfWeek && cell < startDayOfWeek + daysInMonth;

                Panel dayBox = new Panel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(1),
                    BackColor = inCurrentMonthDay ? Color.White : Color.FromArgb(245, 245, 245),
                    BorderStyle = BorderStyle.FixedSingle
                };

                if (inCurrentMonthDay)
                {
                    int dayNum = cell - startDayOfWeek + 1;
                    DateTime cellDate = new DateTime(currentMonth.Year, currentMonth.Month, dayNum);

                    Label lblDay = new Label
                    {
                        Text = dayNum.ToString(),
                        AutoSize = true,
                        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                        ForeColor = Color.FromArgb(30, 42, 35),
                        Location = new Point(dayBox.Width - 20, 4),
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    };

                    if (currentMonth.Year == DateTime.Now.Year &&
                        currentMonth.Month == DateTime.Now.Month &&
                        dayNum == DateTime.Now.Day)
                    {
                        lblDay.BackColor = Color.FromArgb(245, 158, 11);
                        lblDay.ForeColor = Color.White;
                        lblDay.Padding = new Padding(3, 1, 3, 1);
                    }

                    dayBox.Controls.Add(lblDay);
                    AddEventsToDashboardDayCell(dayBox, cellDate);
                }

                tblCalendar.Controls.Add(dayBox, cell % 7, cell / 7);
            }
        }

        private void TriggerEventEdit(Events ev)
        {
            EventSelectedForEdit?.Invoke(ev);

            if (this.FindForm() is WelcomeForm welcome)
            {
                welcome.OpenCalendarPage(openAddEvent: false);
                UC_Calendar? cal = FindCalendarControl(welcome);
                cal?.OpenEventEditor(ev);
            }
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

        private List<Events> GetEventsForDate(DateTime cellDate)
        {
            var list = new List<Events>();

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT id, title, start_date, end_date, category
                                   FROM events
                                   WHERE @cellDate BETWEEN start_date AND end_date
                                   ORDER BY start_date ASC, id ASC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cellDate", cellDate.Date);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new Events
                                {
                                    Id = reader.GetInt32("id"),
                                    Title = reader.GetString("title"),
                                    StartDate = reader.GetDateTime("start_date"),
                                    EndDate = reader.GetDateTime("end_date"),
                                    Category = reader.GetString("category")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load events: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return list;
        }

        private void AddEventsToDashboardDayCell(Panel dayBox, DateTime cellDate)
        {
            int yOffset = 21;
            int cellWidth = Math.Max(30, (tblCalendar.ClientSize.Width / 7) - 12);

            var dayEvents = GetEventsForDate(cellDate);

            if (!IsReadOnly && dayEvents.Count > 0)
            {
                dayBox.Cursor = Cursors.Hand;
                dayBox.Click += (s, args) => TriggerEventEdit(dayEvents[0]);
            }

            foreach (var ev in dayEvents)
            {
                bool isAcademic = ev.Category.Equals("Academic", StringComparison.OrdinalIgnoreCase);
                Color fillColor = isAcademic ? Color.FromArgb(212, 237, 218) : Color.FromArgb(255, 229, 180);
                Color accentColor = isAcademic ? Color.FromArgb(46, 139, 87) : Color.FromArgb(230, 145, 0);

                if (cellDate.Date == ev.StartDate.Date)
                {
                    Label lblEvent = new Label
                    {
                        Text = ev.Title,
                        Font = new Font("Segoe UI", 6.5F, FontStyle.Bold),
                        BackColor = fillColor,
                        ForeColor = accentColor,
                        Location = new Point(3, yOffset),
                        Size = new Size(cellWidth, 15),
                        TextAlign = ContentAlignment.MiddleLeft,
                        Cursor = !IsReadOnly ? Cursors.Hand : Cursors.Default
                    };

                    if (!IsReadOnly)
                    {
                        lblEvent.Click += (s, args) => TriggerEventEdit(ev);
                    }

                    dayBox.Controls.Add(lblEvent);
                    yOffset += 17;
                }
                else
                {
                    Panel spanBar = new Panel
                    {
                        BackColor = accentColor,
                        Location = new Point(3, yOffset + 4),
                        Size = new Size(cellWidth, 3),
                        Cursor = !IsReadOnly ? Cursors.Hand : Cursors.Default
                    };

                    if (!IsReadOnly)
                    {
                        spanBar.Click += (s, args) => TriggerEventEdit(ev);
                    }

                    dayBox.Controls.Add(spanBar);
                    yOffset += 8;
                }
            }
        }

        public void LoadDashboardAnnouncements()
        {
            flpDashAnnouncements.Controls.Clear();

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT title, message, date_posted
                                   FROM announcements
                                   ORDER BY date_posted DESC, id DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string title = reader.GetString("title");
                            string message = reader.GetString("message");
                            DateTime datePosted = reader.GetDateTime("date_posted");
                            AddMiniAnnouncement(title, datePosted.ToString("MMM d, yyyy"), message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load announcements: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddMiniAnnouncement(string title, string dateText, string preview)
        {
            int w = Math.Max(220, flpDashAnnouncements.ClientSize.Width - 8);
            Panel card = new Panel
            {
                Width = w,
                Height = 82,
                BackColor = Color.FromArgb(245, 247, 242),
                Margin = new Padding(0, 0, 0, 10)
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(10, 8),
                AutoSize = true
            };

            Label lblDate = new Label
            {
                Text = dateText,
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.Gray,
                Location = new Point(w - 65, 9),
                Size = new Size(55, 16),
                TextAlign = ContentAlignment.TopRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblBody = new Label
            {
                Text = preview,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(75, 85, 80),
                Location = new Point(10, 32),
                Size = new Size(w - 20, 20),
                AutoEllipsis = true
            };

            LinkLabel lnkMore = new LinkLabel
            {
                Text = "Read more",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                LinkColor = Color.FromArgb(166, 98, 28),
                Location = new Point(10, 56),
                AutoSize = true
            };

            lnkMore.Click += (s, e) =>
            {
                if (this.FindForm() is WelcomeForm welcome)
                {
                    welcome.OpenAnnouncementPage();
                }
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblDate);
            card.Controls.Add(lblBody);
            card.Controls.Add(lnkMore);
            flpDashAnnouncements.Controls.Add(card);
        }

        public void LoadDashboardHistory()
        {
            dvgHistory.Rows.Clear();

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT timestamp, username, role, action
                                   FROM history_logs
                                   ORDER BY timestamp DESC, id DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string ts = reader.GetDateTime("timestamp").ToString("yyyy-MM-dd HH:mm");
                            string user = reader.GetString("username");
                            string role = reader.GetString("role");
                            string action = reader.GetString("action");
                            dvgHistory.Rows.Add(ts, user, role, action);
                        }
                    }
                }

                dvgHistory.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load history logs: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            if (this.FindForm() is WelcomeForm welcome)
            {
                welcome.OpenCalendarPage(openAddEvent: true);
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void lblUser_Click(object sender, EventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void dgvHistory_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dvgHistory_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void pnlHistory_Paint(object sender, PaintEventArgs e) { }
        private void lblHistory_Click(object sender, EventArgs e) { }
        private void lblSun_Click(object sender, EventArgs e) { }
        private void pnlCalendar_Paint(object sender, PaintEventArgs e) { }
        private void flpAnnouncements_Paint(object sender, PaintEventArgs e) { }
        private void flpDashAnnouncements_Paint(object sender, PaintEventArgs e) { }
        private void tblCalendar_Paint(object sender, PaintEventArgs e) { }
    }
}