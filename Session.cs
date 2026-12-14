using System;
using System.Text;
using System.Collections.Generic;
using EDP_FINAL_PROJECT.Models;

namespace EDP_FINAL_PROJECT.Session
{
    public class SessionLogEntry
    {
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
    }

    public class SessionUser
    {
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Super Admin";
        public string StudentId { get; set; } = string.Empty;
        public string CourseAndYear { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime DateAdded { get; set; } = DateTime.Now;
    }

    public static class Session
    {
        public static SessionUser? CurrentUser { get; set; }

        public static List<SessionUser> Accounts { get; } = new List<SessionUser>();

        public static List<AnnouncementModel> Announcements { get; } = new List<AnnouncementModel>();
        public static List<SessionLogEntry> HistoryLog { get; } = new List<SessionLogEntry>();
        public static List<Events> Events { get; } = new List<Events>();

        public static void AddLog(string action)
        {
            HistoryLog.Insert(0, new SessionLogEntry
            {
                Username = CurrentUser?.Username ?? string.Empty,
                Role = CurrentUser?.Role ?? string.Empty,
                Action = action
            });
        }

        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}