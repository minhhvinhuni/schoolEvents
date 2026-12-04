using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace schoolEvents.Areas.Admin.Models
{
    [Table("tblNotification")]
    public class tblNotification
    {
        [Key]
        public long NotificationID { get; set; }

        public string? Title { get; set; }

        public string? Contents { get; set; }

        public long? PostID { get; set; }

        public int? UserID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public bool? IsActive { get; set; }
    }
}