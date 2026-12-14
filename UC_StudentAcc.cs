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
    public partial class UC_StudentAcc : UserControl
    {
        public UC_StudentAcc()
        {
            InitializeComponent();
            pnlstudentDrawer.Visible = false;
            txtPassword.UseSystemPasswordChar = true;
            flpStudentList.FlowDirection = FlowDirection.TopDown;
            flpStudentList.WrapContents = false;
            flpStudentList.AutoScroll = true;

            LoadStudents();
        }

        private List<SessionUser> FetchStudentsFromDb()
        {
            var list = new List<SessionUser>();

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT full_name, username, student_id, course_and_year, created_by, date_added
                                   FROM users
                                   WHERE role = 'Student'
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
                                Role = "Student",
                                StudentId = reader.IsDBNull(reader.GetOrdinal("student_id"))
                                    ? reader.GetString("username")
                                    : reader.GetString("student_id"),
                                CourseAndYear = reader.IsDBNull(reader.GetOrdinal("course_and_year"))
                                    ? ""
                                    : reader.GetString("course_and_year"),
                                CreatedBy = reader.IsDBNull(reader.GetOrdinal("created_by"))
                                    ? "admin.maria"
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
                MessageBox.Show("Failed to load student accounts: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return list;
        }

        private bool InsertStudentToDb(string fullName, string studentId, string courseYear, string password, string createdBy, DateTime dateAdded)
        {
            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"INSERT INTO users (full_name, username, password, role, student_id, course_and_year, created_by, date_added)
                                   VALUES (@full_name, @username, @password, 'Student', @student_id, @course_and_year, @created_by, @date_added)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@full_name", fullName);
                        cmd.Parameters.AddWithValue("@username", studentId);
                        cmd.Parameters.AddWithValue("@password", password);
                        cmd.Parameters.AddWithValue("@student_id", studentId);
                        cmd.Parameters.AddWithValue("@course_and_year", courseYear);
                        cmd.Parameters.AddWithValue("@created_by", createdBy);
                        cmd.Parameters.AddWithValue("@date_added", dateAdded);
                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error while creating student account: " + ex.Message, "Database Error",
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

        private void AddStudentRow(string studentName, string studentIdOrEmail, string courseYear, string createdBy, string dateAdded)
        {
            int rowWidth = Math.Max(750, flpStudentList.ClientSize.Width - (flpStudentList.VerticalScroll.Visible ? 24 : 6));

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
                Text = studentName,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 35),
                Location = new Point(18, 12),
                AutoSize = true
            };

            Label lblSub = new Label
            {
                Text = studentIdOrEmail,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(120, 130, 124),
                Location = new Point(18, 33),
                AutoSize = true
            };

            Label lblCourseYear = new Label
            {
                Text = courseYear,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(45, 55, 48),
                Location = new Point(265, 22),
                AutoSize = true
            };

            Label lblCreatedBy = new Label
            {
                Text = createdBy,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(65, 75, 68),
                Location = new Point(512, 22),
                AutoSize = true
            };

            Label lblDate = new Label
            {
                Text = dateAdded,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(65, 75, 68),
                Location = new Point(726, 22),
                AutoSize = true
            };

            row.Controls.Add(lblName);
            row.Controls.Add(lblSub);
            row.Controls.Add(lblCourseYear);
            row.Controls.Add(lblCreatedBy);
            row.Controls.Add(lblDate);

            flpStudentList.Controls.Add(row);
        }

        private void LoadStudents()
        {
            flpStudentList.Controls.Clear();

            var students = FetchStudentsFromDb();

            foreach (var student in students)
            {
                string idText = string.IsNullOrWhiteSpace(student.StudentId) ? student.Username : student.StudentId;
                string createdByText = string.IsNullOrWhiteSpace(student.CreatedBy) ? "admin.maria" : student.CreatedBy;
                string dateText = student.DateAdded.ToString("MMM d, yyyy");

                AddStudentRow(student.FullName, idText, student.CourseAndYear, createdByText, dateText);
            }

            lblStudentAcc.Text = $"Student Accounts ({flpStudentList.Controls.Count})";
        }

        private void OpenDrawer()
        {
            ClearDrawerFields();
            pnlstudentDrawer.Visible = true;
            pnlstudentDrawer.BringToFront();
            txtFullname.Focus();
        }

        private void ClearDrawerFields()
        {
            txtFullname.Clear();
            txtStudentId.Clear();
            txtCourseYear.Clear();
            txtPassword.Clear();
        }

        private void CloseDrawer()
        {
            pnlstudentDrawer.Visible = false;
            ClearDrawerFields();
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            OpenDrawer();
        }

        private void btnCreateAcc_Click(object sender, EventArgs e)
        {
            string fullName = txtFullname.Text.Trim();
            string studentId = txtStudentId.Text.Trim();
            string courseYear = txtCourseYear.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Please enter the student's full name.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullname.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(studentId))
            {
                MessageBox.Show("Please enter a Student ID.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentId.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(courseYear))
            {
                MessageBox.Show("Please enter Course _Year (e.g., BSIT - 1A).", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCourseYear.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter a password.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            string actorUser = AppSession.CurrentUser?.Username ?? "admin.maria";
            string actorRole = AppSession.CurrentUser?.Role ?? "Admin";
            DateTime now = DateTime.Now;

            if (InsertStudentToDb(fullName, studentId, courseYear, password, actorUser, now))
            {
                InsertHistoryLogToDb(actorUser, actorRole, $"Added student account: {fullName} ({studentId})");
                LoadStudents();
                CloseDrawer();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CloseDrawer();
        }

        private void btnx_Click_1(object sender, EventArgs e)
        {
            CloseDrawer();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void pnlStudentAccDrawer_Paint(object sender, PaintEventArgs e) { }
        private void lblDateAdd_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void pnlstudentDrawer_Paint(object sender, PaintEventArgs e) { }
        private void txtCourseYear_Click(object sender, EventArgs e) { }
        private void txtPassword_Click(object sender, EventArgs e) { }
        private void btnx_Click(object sender, EventArgs e) { }
        private void txtFullname_TextChanged(object sender, EventArgs e) { }
        private void txtStudentId_TextChanged(object sender, EventArgs e) { }
        private void lblNewAcc_Click(object sender, EventArgs e) { }
        private void PnlHeaderStudentAcc_Paint(object sender, PaintEventArgs e) { }

        private void lblStudentAcc_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}