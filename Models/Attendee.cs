using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ButheleziLS_Assign1.Models
{
    [Table("Attendee")]
    public class Attendee
    {
        [Key]
        public int AttendeeId { get; set; }

        [Required(ErrorMessage = "Please enter your name")]
        [DisplayName("Name")]
        public string AttendeeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email address")]
        [RegularExpression(@".+\@.+\..+", ErrorMessage = "Please enter a valid email address")]
        [DisplayName("Email")]
        public string AttendeeEmail { get; set; } = string.Empty;

        [Required]
        public int EventId { get; set; }

        // Navigation property
        [ForeignKey("EventId")]
        public Event? Event { get; set; }
    }
}
