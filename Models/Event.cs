using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ButheleziLS_Assign1.Models
{
    [Table("Event")]
    public class Event
    {
        [Key]
        public int EventId { get; set; }
        [Required]
        public string EventTitle { get; set; } = string.Empty;

        [Required]
        [DisplayName("Deescription")]
        public string EventDescription { get; set; } = string.Empty;

        [Required]
        [DisplayName("Start Date")]
        public DateTime EventStartDate { get; set; }
        [DisplayName("End Date")]
        public DateTime? EventEndDate { get; set; }

        [Required]
        [DisplayName("Location")]
        public string EventLocation { get; set; } = string.Empty;

        [Required]
        public int EventMaxAttendees { get; set; }

        public int EventRegistrations { get; set; } = 0;

        //Navigation Property 
        public ICollection<Attendee> Attendees { get; set; } = new List<Attendee>();

    }
}
