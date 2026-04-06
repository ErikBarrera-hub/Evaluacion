using System.ComponentModel.DataAnnotations;

namespace TuProyecto.Models
{
    public class Hotel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        public string Direccion { get; set; }

        [Range(1, 10000)]
        public decimal PrecioPorNoche { get; set; }

        public string Descripcion { get; set; }
    }
}