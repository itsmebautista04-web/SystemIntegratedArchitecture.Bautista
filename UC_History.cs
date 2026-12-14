using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EDP_FINAL_PROJECT
{
    public partial class UC_History : UserControl
    {
        private sealed class HistoryRow
        {
            public string DateTimeText { get; set; } = string.Empty;
            public string User { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public string Action { get; set; } = string.Empty;
        }

        public UC_History()
        {
            InitializeComponent();
            this.VisibleChanged += UC_History_VisibleChanged;
            LoadHistory();
        }

        private void UC_History_VisibleChanged(object? sender, EventArgs e)
        {
            if (this.Visible)
            {
                LoadHistory();
            }
        }

        private List<HistoryRow> FetchHistoryLogsFromDb()
        {
            var list = new List<HistoryRow>();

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
                            DateTime ts = reader.GetDateTime("timestamp");

                            list.Add(new HistoryRow
                            {
                                DateTimeText = ts.ToString("MMM dd, yyyy hh:mm tt"),
                                User = reader.GetString("username"),
                                Role = reader.GetString("role"),
                                Action = reader.GetString("action")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load history logs: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return list;
        }

        public void LoadHistory()
        {
            dvgHistory.Rows.Clear();

            foreach (var item in FetchHistoryLogsFromDb())
            {
                dvgHistory.Rows.Add(item.DateTimeText, item.User, item.Role, item.Action);
            }

            dvgHistory.ClearSelection();
        }

        private void pnlHistory_Paint(object sender, PaintEventArgs e) { }
        private void dvgHistory_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}