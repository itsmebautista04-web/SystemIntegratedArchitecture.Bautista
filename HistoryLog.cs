using System;
using System.Collections.Generic;

namespace EDP_FINAL_PROJECT.Models
{
    public class HistoryEntry
    {
        public string DateTimeText { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
    }

    public static class HistoryLog
    {
        public static List<HistoryEntry> Entries { get; } = new List<HistoryEntry>();

        public static void Add(string user, string role, string action, DateTime? timestamp = null)
        {
            DateTime dt = timestamp ?? DateTime.Now;
            Entries.Insert(0, new HistoryEntry
            {
                DateTimeText = dt.ToString("MMM d, yyyy • h:mm tt"),
                User = user,
                Role = role,
                Action = action
            });
        }
    }
}