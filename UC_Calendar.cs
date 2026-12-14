using EDP_FINAL_PROJECT.Models;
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
    public partial class UC_Calendar : UserControl
    {
        private DateTime currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        private Events? _editingEvent = null;

        public UC_Calendar()
        {
            InitializeComponent();

            cbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategory.Items.Clear();
            cbCategory.Items.AddRange(new object[] { "Academic", "Activity" });
            cbCategory.SelectedIndex = 0;

            bool isStudent = string.Equals(AppSession.CurrentUser?.Role, "Student", StringComparison.OrdinalIgnoreCase);
            btnAddEvent.Visible = !isStudent;

            if (pnlAddEventDrawer != null)
            {
                pnlAddEventDrawer.Visible = false;
            }

            SetMonth(currentMonth);
            LoadUpcomingEvents();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsReadOnly { get; set; }

        public void ApplyPermissions()
        {
            btnAddEvent.Visible = !IsReadOnly;
            RenderCalendar();
            LoadUpcomingEvents();
        }

        private void SetMonth(DateTime newMonth)
        {
            currentMonth = new DateTime(newMonth.Year, newMonth.Month, 1);
            lblMonthYear.Text = currentMonth.ToString("MMMM yyyy");
            RenderCalendar();
        }

        private void btnPrevMonth_Click(object sender, EventArgs e)
        {
            SetMonth(currentMonth.AddMonths(-1));
        }

        private void btnNextMonth_Click(object sender, EventArgs e)
        {
            SetMonth(currentMonth.AddMonths(1));
        }

        private List<Events> FetchEventsFromDb()
        {
            var list = new List<Events>();

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT title, start_date, end_date, category
                                   FROM events
                                   ORDER BY start_date ASC, end_date ASC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Events
                            {
                                Title = reader.GetString("title"),
                                StartDate = reader.GetDateTime("start_date"),
                                EndDate = reader.GetDateTime("end_date"),
                                Category = reader.IsDBNull(reader.GetOrdinal("category"))
                                    ? "Academic"
                                    : reader.GetString("category")
                            });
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

        private bool InsertEventToDb(string title, DateTime startDate, DateTime endDate, string category)
        {
            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"INSERT INTO events (title, start_date, end_date, category)
                                   VALUES (@title, @start_date, @end_date, @category)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@start_date", startDate.Date);
                        cmd.Parameters.AddWithValue("@end_date", endDate.Date);
                        cmd.Parameters.AddWithValue("@category", category);
                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error while saving event: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool UpdateEventInDb(Events originalEvent, string newTitle, DateTime newStartDate, DateTime newEndDate, string newCategory)
        {
            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"UPDATE events
                                   SET title = @new_title,
                                       start_date = @new_start_date,
                                       end_date = @new_end_date,
                                       category = @new_category
                                   WHERE title = @old_title
                                     AND start_date = @old_start_date
                                     AND end_date = @old_end_date
                                   LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@new_title", newTitle);
                        cmd.Parameters.AddWithValue("@new_start_date", newStartDate.Date);
                        cmd.Parameters.AddWithValue("@new_end_date", newEndDate.Date);
                        cmd.Parameters.AddWithValue("@new_category", newCategory);
                        cmd.Parameters.AddWithValue("@old_title", originalEvent.Title);
                        cmd.Parameters.AddWithValue("@old_start_date", originalEvent.StartDate.Date);
                        cmd.Parameters.AddWithValue("@old_end_date", originalEvent.EndDate.Date);
                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error while updating event: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool DeleteEventFromDb(Events ev)
        {
            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"DELETE FROM events
                                   WHERE title = @title
                                     AND start_date = @start_date
                                     AND end_date = @end_date
                                   LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@title", ev.Title);
                        cmd.Parameters.AddWithValue("@start_date", ev.StartDate.Date);
                        cmd.Parameters.AddWithValue("@end_date", ev.EndDate.Date);
                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error while deleting event: " + ex.Message, "Database Error",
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

        private void RenderCalendar()
        {
            tblCalendar.Controls.Clear();

            List<Events> allEvents = FetchEventsFromDb();
            int startDayOfWeek = (int)currentMonth.DayOfWeek;
            int daysInMonth = DateTime.DaysInMonth(currentMonth.Year, currentMonth.Month);

            for (int cell = 0; cell < 42; cell++)
            {
                bool isCurrentMonthDay = cell >= startDayOfWeek && cell < startDayOfWeek + daysInMonth;

                Panel dayBox = new Panel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(3),
                    BackColor = isCurrentMonthDay ? Color.White : Color.FromArgb(245, 248, 243),
                    BorderStyle = BorderStyle.FixedSingle
                };

                if (isCurrentMonthDay)
                {
                    int dayNum = cell - startDayOfWeek + 1;
                    DateTime cellDate = new DateTime(currentMonth.Year, currentMonth.Month, dayNum);

                    Label lblDay = new Label
                    {
                        Text = dayNum.ToString(),
                        AutoSize = true,
                        Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                        ForeColor = Color.FromArgb(30, 41, 35),
                        Location = new Point(dayBox.Width - 28, 4),
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    };

                    if (currentMonth.Year == DateTime.Now.Year &&
                        currentMonth.Month == DateTime.Now.Month &&
                        dayNum == DateTime.Now.Day)
                    {
                        lblDay.BackColor = Color.FromArgb(245, 158, 11);
                        lblDay.ForeColor = Color.White;
                        lblDay.Padding = new Padding(4, 1, 4, 1);
                    }

                    dayBox.Controls.Add(lblDay);
                    AddEventsToDayCell(dayBox, cellDate, allEvents);
                }

                tblCalendar.Controls.Add(dayBox, cell % 7, cell / 7);
            }
        }

        private void AddEventsToDayCell(Panel dayBox, DateTime cellDate, List<Events> allEvents)
        {
            int yOffset = 24;
            int cellWidth = Math.Max(40, (tblCalendar.ClientSize.Width / 7) - 14);

            var dayEvents = allEvents
                .Where(ev => cellDate.Date >= ev.StartDate.Date && cellDate.Date <= ev.EndDate.Date)
                .ToList();

            if (!IsReadOnly && dayEvents.Count > 0)
            {
                dayBox.Cursor = Cursors.Hand;
                dayBox.Click += (s, args) =>
                {
                    if (dayEvents.Count == 1)
                    {
                        OpenEventEditor(dayEvents[0]);
                    }
                    else
                    {
                        string listText = string.Join(
                            Environment.NewLine,
                            dayEvents.Select((e, idx) => $"{idx + 1}. {e.Title} ({e.Category})")
                        );
                        MessageBox.Show(
                            $"Multiple events on this day:\n\n{listText}\n\nOpening the first event to edit.",
                            "Events on Selected Date",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        OpenEventEditor(dayEvents[0]);
                    }
                };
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
                        Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                        BackColor = fillColor,
                        ForeColor = accentColor,
                        Location = new Point(4, yOffset),
                        Size = new Size(Math.Max(40, dayBox.Width - 8), 18),
                        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                        Cursor = !IsReadOnly ? Cursors.Hand : Cursors.Default
                    };

                    if (!IsReadOnly)
                    {
                        lblEvent.Click += (s, args) => OpenEventEditor(ev);
                    }

                    dayBox.Controls.Add(lblEvent);
                    yOffset += 21;
                }
                else
                {
                    Panel spanBar = new Panel
                    {
                        BackColor = accentColor,
                        Location = new Point(4, yOffset + 4),
                        Size = new Size(cellWidth, 3),
                        Cursor = !IsReadOnly ? Cursors.Hand : Cursors.Default
                    };

                    if (!IsReadOnly)
                    {
                        spanBar.Click += (s, args) => OpenEventEditor(ev);
                    }

                    dayBox.Controls.Add(spanBar);
                    yOffset += 10;
                }
            }
        }

        public void OpenEventEditor(Events ev)
        {
            _editingEvent = ev;
            txtEventTitle.Text = ev.Title;
            dtpStartDate.Value = ev.StartDate;
            dtpEndDate.Value = ev.EndDate;
            cbCategory.SelectedItem = ev.Category;
            btnSaveEvent.Text = "Save Changes";
            pnlAddEventDrawer.Visible = true;
            pnlAddEventDrawer.BringToFront();
            txtEventTitle.Focus();
        }

        public void ShowAddEventPanel()
        {
            _editingEvent = null;
            txtEventTitle.Clear();
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;
            btnSaveEvent.Text = "Save Event";

            if (cbCategory.Items.Count == 0)
            {
                cbCategory.Items.AddRange(new object[] { "Academic", "Activity" });
            }
            cbCategory.SelectedIndex = 0;

            pnlAddEventDrawer.Visible = true;
            pnlAddEventDrawer.BringToFront();
            txtEventTitle.Focus();
        }

        private void HideAddEventPanel()
        {
            _editingEvent = null;
            btnSaveEvent.Text = "Save Event";
            pnlAddEventDrawer.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HideAddEventPanel();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            HideAddEventPanel();
        }

        private void btnSaveEvent_Click(object sender, EventArgs e)
        {
            string title = txtEventTitle.Text.Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter an event title.", "Missing Title", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEventTitle.Focus();
                return;
            }

            if (dtpEndDate.Value.Date < dtpStartDate.Value.Date)
            {
                MessageBox.Show("End date cannot be earlier than start date.", "Invalid Dates", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string category = cbCategory.SelectedItem?.ToString() ?? "Academic";
            string actorUser = AppSession.CurrentUser?.Username ?? "superadmin";
            string actorRole = AppSession.CurrentUser?.Role ?? "Super Admin";

            if (_editingEvent != null)
            {
                if (UpdateEventInDb(_editingEvent, title, dtpStartDate.Value.Date, dtpEndDate.Value.Date, category))
                {
                    InsertHistoryLogToDb(actorUser, actorRole, $"Edited event: {title}");
                    MessageBox.Show("Event updated successfully.", "Updated",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HideAddEventPanel();
                    RenderCalendar();
                    LoadUpcomingEvents();
                }
            }
            else
            {
                if (InsertEventToDb(title, dtpStartDate.Value.Date, dtpEndDate.Value.Date, category))
                {
                    InsertHistoryLogToDb(actorUser, actorRole, $"Added event: {title}");
                    MessageBox.Show("Event saved successfully.", "Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HideAddEventPanel();
                    RenderCalendar();
                    LoadUpcomingEvents();
                }
            }
        }

        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            ShowAddEventPanel();
        }

        public void LoadUpcomingEvents()
        {
            flpUpcomingEvents.Controls.Clear();

            DateTime today = DateTime.Today;

            var upcomingEvents = FetchEventsFromDb()
                .Where(ev => ev.EndDate.Date >= today)
                .OrderBy(ev => ev.StartDate)
                .ToList();

            foreach (var ev in upcomingEvents)
            {
                string rangeText = ev.StartDate.Date == ev.EndDate.Date
                    ? ev.StartDate.ToString("MMM d")
                    : ev.StartDate.Month == ev.EndDate.Month
                        ? $"{ev.StartDate:MMM d} – {ev.EndDate:dd}"
                        : $"{ev.StartDate:MMM d} – {ev.EndDate:MMM d}";

                AddUpcomingEventCard(ev, rangeText);
            }
        }

        private void AddUpcomingEventCard(Events ev, string dateRange)
        {
            int cardWidth = Math.Max(200, flpUpcomingEvents.ClientSize.Width - 10);
            bool isAcademic = ev.Category.Equals("Academic", StringComparison.OrdinalIgnoreCase);

            Color badgeBack = isAcademic ? Color.FromArgb(212, 237, 218) : Color.FromArgb(255, 229, 180);
            Color badgeFore = isAcademic ? Color.FromArgb(25, 105, 60) : Color.FromArgb(160, 95, 0);

            Label lblBadge = new Label
            {
                Text = ev.Category,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                BackColor = badgeBack,
                ForeColor = badgeFore,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true,
                Padding = new Padding(6, 3, 6, 3)
            };
            int badgeWidth = lblBadge.PreferredSize.Width;
            int titleWidth = Math.Max(60, cardWidth - badgeWidth - 26);

            Font titleFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            Size measuredTitle = TextRenderer.MeasureText(
                ev.Title,
                titleFont,
                new Size(titleWidth, 100),
                TextFormatFlags.WordBreak
            );
            int titleHeight = Math.Max(20, measuredTitle.Height);

            Label lblTitle = new Label
            {
                Text = ev.Title,
                Font = titleFont,
                ForeColor = Color.FromArgb(30, 30, 30),
                Location = new Point(12, 12),
                Size = new Size(titleWidth, titleHeight)
            };

            int dateY = lblTitle.Bottom + 4;
            Label lblDate = new Label
            {
                Text = dateRange,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.Gray,
                Location = new Point(12, dateY),
                AutoSize = true
            };

            int cardHeight = Math.Max(68, dateY + 26);

            Panel card = new Panel
            {
                Width = cardWidth,
                Height = cardHeight,
                BackColor = Color.FromArgb(245, 247, 245),
                Margin = new Padding(0, 0, 0, 10)
            };

            if (!IsReadOnly)
            {
                Button btnEdit = new Button
                {
                    Text = "Edit",
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    Size = new Size(48, 22),
                    Location = new Point(12, dateY + 22)
                };
                btnEdit.Click += (s, args) => OpenEventEditor(ev);

                Button btnDelete = new Button
                {
                    Text = "Delete",
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    Size = new Size(56, 22),
                    Location = new Point(66, dateY + 22)
                };
                btnDelete.Click += (s, args) =>
                {
                    DialogResult confirm = MessageBox.Show(
                        $"Are you sure you want to delete \"{ev.Title}\"?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes && DeleteEventFromDb(ev))
                    {
                        string actorUser = AppSession.CurrentUser?.Username ?? "superadmin";
                        string actorRole = AppSession.CurrentUser?.Role ?? "Super Admin";
                        InsertHistoryLogToDb(actorUser, actorRole, $"Deleted event: {ev.Title}");
                        RenderCalendar();
                        LoadUpcomingEvents();
                    }
                };

                card.Controls.Add(btnEdit);
                card.Controls.Add(btnDelete);
                card.Height = Math.Max(cardHeight, dateY + 52);
            }

            lblBadge.Location = new Point(cardWidth - badgeWidth - 10, (card.Height - lblBadge.PreferredSize.Height) / 2);
            lblBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblDate);
            card.Controls.Add(lblBadge);
            flpUpcomingEvents.Controls.Add(card);
        }

        private void pnlCalendar_Paint(object sender, PaintEventArgs e) { }
        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void lblStartDate_Click(object sender, EventArgs e) { }
        private void pnlAddEventDrawer_Paint(object sender, PaintEventArgs e) { }
    }
}