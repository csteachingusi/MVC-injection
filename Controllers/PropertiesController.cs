using Microsoft.AspNetCore.Mvc;
using MVC_injection.Models;
using MVC_injection.Services;

namespace MVC_injection.Controllers
{
    public class PropertiesController : Controller
    {
        private readonly IPropertyService _service;

        public PropertiesController(IPropertyService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var properties = _service.GetAll();
            return View(properties);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Property property)
        {
            if (ModelState.IsValid)
            {
                _service.Add(property);
                return RedirectToAction("Index");
            }
            return View(property);
        }

        public IActionResult Edit(int id)
        {
            var property = _service.GetById(id);
            if (property == null)
                return NotFound();

            return View(property);
        }

        [HttpPost]
        public IActionResult Edit(Property property)
        {
            if (ModelState.IsValid)
            {
                _service.Update(property);
                return RedirectToAction("Index");
            }
            return View(property);
        }

        public IActionResult Delete(int id)
        {
            var property = _service.GetById(id);
            if (property == null)
                return NotFound();

            return View(property);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction("Index");
        }

    }
}
