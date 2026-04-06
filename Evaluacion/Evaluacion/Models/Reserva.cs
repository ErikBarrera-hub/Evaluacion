using System;

namespace TuProyecto.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        public int HotelId { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }
    }
}