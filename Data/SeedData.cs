using Microsoft.EntityFrameworkCore;
using ButheleziLS_Assign1.Models;

namespace ButheleziLS_Assign1.Data
{
    public class SeedData
    {
        public static void Intialize(ApplicationDbContext context)
        {
            if (context.Events.Any())
            {
                return;
            }

            var events = new List<Event>
            {
                new Event
                {
                    EventTitle = "Annual Business Leadership Summit",
                    EventDescription = "A full-day summit bringing together business leaders and entrepreneurs to share insights on the future of commerce and innovation.",
                    EventStartDate = new DateTime(2026, 6, 10, 8, 0, 0),
                    EventEndDate = new DateTime(2026, 6, 11, 17, 0, 0),
                    EventLocation = "Cape Town International Convention Centre",
                    EventMaxAttendees = 200,
                    EventRegistrations = 0
                },
                new Event
                {
                    EventTitle = "Digital Photography Workshop",
                    EventDescription = "An intensive three-day photography workshop covering composition, lighting techniques, and post-processing with industry professionals.",
                    EventStartDate = new DateTime(2026, 7, 5, 9, 0, 0),
                    EventEndDate = new DateTime(2026, 7, 7, 16, 0, 0),
                    EventLocation = "Johannesburg Art Gallery, Ground Floor Studio",
                    EventMaxAttendees = 30,
                    EventRegistrations = 0
                },
                new Event
                {
                    EventTitle = "One-on-One Career Coaching Session",
                    EventDescription = "A personalised career coaching session with a certified career consultant. Limited to one attendee only — book your exclusive slot now!",
                    EventStartDate = new DateTime(2026, 8, 20, 10, 0, 0),
                    EventEndDate = null,
                    EventLocation = "Online (Zoom)",
                    EventMaxAttendees = 1,
                    EventRegistrations = 0
                }
            };

            context.Events.AddRange(events);
            context.SaveChanges();
        }
    }
}
