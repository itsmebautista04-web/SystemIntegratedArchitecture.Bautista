using System;
using System.Collections.Generic;
using System.Text;

namespace EDP_FINAL_PROJECT.Models
{
    public class AnnouncementModel
    {
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime DatePosted { get; set; }
        public int Id { get; set; }
    }

    public static class AnnouncementStorage
    {
        public static List<AnnouncementModel> AllAnnouncements { get; } = new List<AnnouncementModel>
        {
            new AnnouncementModel
            {
                Title = "Midterm Exam Schedule",
                Message = "Midterm exams start on Nov 16. 2026 ",
                DatePosted = new DateTime(2026, 11, 12)
            }
        };
    }
}
