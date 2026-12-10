using Microsoft.AspNetCore.Mvc.Rendering;

namespace schoolEvents.Areas.Admin.Models
{
    public class AttendanceRow
    {
        public int RegistrationID { get; set; }
        public long PostID { get; set; }
        public string? EventTitle { get; set; }
        public string? StudentCode { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateTime? CheckInDate { get; set; }
    }

    public class AttendanceIndexViewModel
    {
        public List<AttendanceRow> Rows { get; set; } = new();
        public List<SelectListItem> Events { get; set; } = new();
        public long? PostId { get; set; }
        public string? Keyword { get; set; }
        public int CountAttended { get; set; }
        public int CountNotYet { get; set; }
        public int Rate { get; set; }   // tỉ lệ % đã điểm danh
    }
}