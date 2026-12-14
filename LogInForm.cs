using EDP_FINAL_PROJECT.Session;
using System.Linq;
using AppSession = EDP_FINAL_PROJECT.Session.Session;
using MySqlConnector;
using System.Diagnostics.Eventing.Reader;

namespace EDP_FINAL_PROJECT
{
    public partial class LogInForm : Form
    {
        public LogInForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Missing Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT id, full_name, username, role, student_id, course_and_year
                                   FROM users
                                   WHERE username = @username AND password = @password
                                   LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                AppSession.CurrentUser = new SessionUser
                                {
                                    FullName = reader.GetString("full_name"),
                                    Username = reader.GetString("username"),
                                    Role = reader.GetString("role"),
                                    StudentId = reader.IsDBNull(reader.GetOrdinal("student_id")) ? string.Empty : reader.GetString("student_id"),
                                    CourseAndYear = reader.IsDBNull(reader.GetOrdinal("course_and_year")) ? string.Empty : reader.GetString("course_and_year")
                                };

                                WelcomeForm welcomeForm = new WelcomeForm();
                                welcomeForm.FormClosed += (s, args) =>
                                {
                                    textBox1.Clear();
                                    textBox2.Clear();
                                    this.Show();
                                    textBox1.Focus();
                                };

                                this.Hide();
                                welcomeForm.Show();
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password.", "Login Failed",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Connection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LogInForm_Load(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}