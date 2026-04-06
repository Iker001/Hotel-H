using System.ComponentModel.DataAnnotations;

namespace HotelHub.Web.Models
{
    public class Habitacion
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Numero { get; set; }

        public int TipoHabitacionId { get; set; }
        public TipoHabitacion TipoHabitacion { get; set; }

        [Required]
        public string Estado { get; set; } // Ej: "Disponible", "Ocupada", "Mantenimiento"

        // Relación con reservas
        public ICollection<Reserva> Reservas { get; set; }
    }
}
