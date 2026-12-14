using System;
using System.Collections.Generic;
using System.Text;

namespace EDP_FINAL_PROJECT.Models
{
    public class Events
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Category { get; set; } = string.Empty;
    }

    public static class EventStorage
    {
        public static List<Events> AllEvents { get; } = new List<Events>();
    }
}