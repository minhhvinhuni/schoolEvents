namespace schoolEvents.Areas.Admin.Models
{
    public class EventStat
    {
        public long PostID { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Registered { get; set; }   // đã đăng ký, chưa điểm danh
        public int Attended { get; set; }     // đã điểm danh
        public int Cancelled { get; set; }    // đã hủy

        public int Total => Registered + Attended;   // đăng ký còn hiệu lực
        public int Rate => Total == 0 ? 0 : (int)Math.Round(Attended * 100.0 / Total);
    }

    public class DashboardViewModel
    {
        // Thẻ số liệu
        public int TotalEvents { get; set; }
        public int TotalRegistrations { get; set; }   // Registered + Attended
        public int TotalAttended { get; set; }
        public int AttendRate { get; set; }
        public int TotalCancelled { get; set; }
        public int TotalUsers { get; set; }

        // Biểu đồ / bảng
        public List<EventStat> Events { get; set; } = new();
        public List<string> DailyLabels { get; set; } = new();
        public List<int> DailyCounts { get; set; } = new();
    }
}