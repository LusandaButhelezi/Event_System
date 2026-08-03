using ButheleziLS_Assign1.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ButheleziLS_Assign1.Controllers
{
    

    //Home Controller
    public class EventController : Controller
    {

        private readonly IEventRepository _repository;

        public EventController(IEventRepository repository)
        {
            _repository = repository;
        }
        //Displaying the homepage
        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                var events = _repository.GetAllEvents();
                return View(events);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "An error occurred while loading events: " + ex.Message;
                return View("Error");
            }
           
        }
        public IActionResult Details(int eventId)
        {
            try
            {
                var ev = _repository.GetEventbyId(eventId);
                if (ev==null)
                {
                    return NotFound();
                }
                return View(ev);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "An error occurred while loading the event details: " + ex.Message;
                return View("Error");
            }
        }
    }
} 
