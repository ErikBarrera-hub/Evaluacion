using Microsoft.AspNetCore.Mvc;
using TuProyecto.Data;
using TuProyecto.Models;
using Microsoft.AspNetCore.Authorization;

namespace TuProyecto.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class HotelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HotelController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var hoteles = _context.Hoteles.ToList();
            return View(hoteles);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Hotel hotel)
        {
            if (ModelState.IsValid)
            {
                _context.Hoteles.Add(hotel);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(hotel);
        }

        public IActionResult Edit(int id)
        {
            var hotel = _context.Hoteles.Find(id);
            return View(hotel);
        }

        [HttpPost]
        public IActionResult Edit(Hotel hotel)
        {
            if (ModelState.IsValid)
            {
                _context.Hoteles.Update(hotel);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(hotel);
        }

        public IActionResult Delete(int id)
        {
            var hotel = _context.Hoteles.Find(id);
            return View(hotel);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var hotel = _context.Hoteles.Find(id);
            _context.Hoteles.Remove(hotel);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}