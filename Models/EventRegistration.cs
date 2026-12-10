using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace schoolEvents.Models;

[Table("EventRegistrations")]
public class EventRegistration
{
    public const string StatusRegistered = "Registered";
    public const string StatusCancelled = "Cancelled";
    public const string StatusAttended = "Attended";

    [Key]
    public int RegistrationID { get; set; }

    [Required]
    public long PostID { get; set; }

    [Required]
    public int UserID { get; set; }

    [StringLength(30)]
    [Display(Name = "Mã sinh viên")]
    public string? StudentCode { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    [StringLength(100)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(20)]
    [Display(Name = "Số điện thoại")]
    public string? Phone { get; set; }

    [Display(Name = "Ngày đăng ký")]
    public DateTime RegisteredAt { get; set; } = DateTime.Now;

    [StringLength(20)]
    [Display(Name = "Trạng thái")]
    public string Status { get; set; } = StatusRegistered;

    [Display(Name = "Giờ điểm danh")]
    public DateTime? CheckInDate { get; set; }
}