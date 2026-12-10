using Microsoft.AspNetCore.Mvc.Rendering;

namespace schoolEvents.Areas.Admin.Models
{
    public class AttendeeRow
    {
        public int RegistrationID { get; set; }
        public long PostID { get; set; }
        public string? EventTitle { get; set; }
        public string? StudentCode { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateTime RegisteredAt { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class AttendeeIndexViewModel
    {
        public List<AttendeeRow> Rows { get; set; } = new();
        public List<SelectListItem> Events { get; set; } = new();
        public long? PostId { get; set; }
        public string? Status { get; set; }
        public string? Keyword { get; set; }
        public int CountRegistered { get; set; }
        public int CountCancelled { get; set; }
    }
}