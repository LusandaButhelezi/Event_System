using ButheleziLS_Assign1.Models;
using ButheleziLS_Assign1.Data;
using ButheleziLS_Assign1.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ButheleziLS_Assign1.Controllers
{
    public class AttendeeController : Controller
    {
        private readonly IEventRepository _Repository;
        public AttendeeController(IEventRepository Repository)
        {
            _Repository = Repository;
        }
        [HttpGet]
        //Registration of the Attendees
        public IActionResult Register(int eventId)
        {
            try
            {
                var ev = _Repository.GetEventbyId(eventId);
                if (ev == null)
                {
                    return NotFound();
                }

                var attendee = new Attendee { EventId = eventId };
                ViewBag.EventTitle = ev.EventTitle;
                return View(attendee);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "An error occurred while loading the registration form: " + ex.Message;
                return View("Error");
            }
        }
        //Post attendee registration 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Attendee attendee)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var Event = _Repository.GetEventbyId(attendee.EventId);
                    if (Event != null)
                    {
                        Event.EventRegistrations++;
                    }

                    _Repository.AddAttendee(attendee);
                    _Repository.SaveChanges();

                    return RedirectToAction("Confirmation", new { eventId = attendee.EventId });
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Unable to save changes. " +
                        "Try again, and if the problem persists, " +
                        "contact your system administrator.");
                }
            }
            return View(attendee);
        }

        [HttpGet]
        public IActionResult Confirmation(int eventId)
        {

            try
            {
                var myEvent = _Repository.GetEventWithAttendees(eventId);
                if (myEvent == null)
                {
                    return NotFound();
                }
                return View(myEvent);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "An error occurred while loading the confirmation page: " + ex.Message;
                return View("Error");
            }
        }

    }// End of Controller
    
    
}
