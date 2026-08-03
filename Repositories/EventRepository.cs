using Microsoft.EntityFrameworkCore;
using ButheleziLS_Assign1.Data;
using ButheleziLS_Assign1.Models;

namespace ButheleziLS_Assign1.Repositories
{
    //inherits from the interface 
    public class EventRepository: IEventRepository
    {
        private readonly ApplicationDbContext _context;
        public EventRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Event> GetAllEvents()
        {
            return _context.Events
                .OrderBy(e => e.EventStartDate)
                .ToList();
        }
        public Event? GetEventbyId(int eventId)
        {
            return _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefault(e => e.EventId == eventId);
        }

        public void AddAttendee(Attendee attendee)
        {
            _context.Attendees.Add(attendee);
        }


        public IEnumerable<Attendee> GetAttendeesByEventId(int eventId)
        {
            return _context.Attendees
                .Where(a => a.EventId == eventId)
                .ToList();
        }

     
       
        public Event? GetEventWithAttendees(int eventId)
        {
            return _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefault(e => e.EventId == eventId);
        }
        public void SaveChanges()
        {
            _context.SaveChanges();
        }
        


    }
}
