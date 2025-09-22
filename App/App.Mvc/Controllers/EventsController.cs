using App.Mvc.Models;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;

namespace App.Mvc.Controllers
{
    public class EventsController : Controller
    {

        private static List<EventModel> eventList = new()
        {
            new EventModel
            {
                Id = 1,
                Title = "Konferans",
                Description = "Yazılım Konferansı",
                Date = DateTime.Now
            },
            new EventModel
            {
                Id = 2,
                Title = "Workshop",
                Description = "MVC Workshop Etkinligi",
                Date = DateTime.Now
            }
        };
        public IActionResult List()
        {
            ViewBag.EventList = eventList;
            return View();
        }
        

        public IActionResult Details(int id)
        {
            var item = eventList.FirstOrDefault(x => x.Id == id);
            if (item is null) return NotFound();
            return View(item);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(EventModel model)
        {
            if (!ModelState.IsValid) return View(model);
            model.Id = eventList.Any() ? eventList.Max(x => x.Id) + 1 : 1;
            eventList.Add(model);
            return RedirectToAction(nameof(List));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = eventList.Find(x => x.Id == id);
            if (item is null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(EventModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var item = eventList.Find(x => x.Id == model.Id);
            if (item is null) return NotFound();

            item.Title = model.Title;
            item.Description = model.Description;
            item.Date = model.Date;
            return RedirectToAction(nameof(List));
        }

        public IActionResult Delete(int id)
        {
            var item = eventList.Find(x => x.Id == id);
            if (item is null) return NotFound();
            eventList.Remove(item);
            return RedirectToAction(nameof(List));
        }
    }
}
