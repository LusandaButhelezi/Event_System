using Microsoft.EntityFrameworkCore;
using ButheleziLS_Assign1.Models;

namespace ButheleziLS_Assign1.Repositories
{
    // interface to define methods that must be implemented by the EventRepository
    public interface IEventRepository
    {
        //Methods for the events
       IEnumerable<Event> GetAllEvents();
        Event? GetEventbyId(int eventId);

        //Attendee methods
        void AddAttendee(Attendee attendee);
        IEnumerable<Attendee> GetAttendeesByEventId(int eventId); 
   
        Event? GetEventWithAttendees(int id);
        void SaveChanges();

    }
}
