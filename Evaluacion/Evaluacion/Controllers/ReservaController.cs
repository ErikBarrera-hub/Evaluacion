using Microsoft.AspNetCore.Mvc;
using TuProyecto.Models;

namespace TuProyecto.Controllers
{
    public class ReservaController : Controller
    {
        // GET: /Reserva/Create?hotelId=1
        public IActionResult Create(int hotelId)
        {
            var reserva = new Reserva
            {
                HotelId = hotelId
            };

            return View(reserva);
        }

        // POST: /Reserva/Create
        [HttpPost]
        public IActionResult Create(Reserva reserva)
        {
            // ⚠️ Aquí normalmente guardarías en la base de datos

            // Ejemplo:
            // _context.Reservas.Add(reserva);
            // _context.SaveChanges();

            // Redirige al listado de hoteles
            return RedirectToAction("Index", "Hotel");
        }
    }
}