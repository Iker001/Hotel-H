using System.ComponentModel.DataAnnotations;

namespace HotelHub.Web.Models
{
    public class Habitacion
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Numero { get; set; } = null!;

        public int TipoHabitacionId { get; set; }
        public TipoHabitacion? TipoHabitacion { get; set; }

        [Required]
        public string Estado { get; set; } = "Disponible";

        // Relación con reservas
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}
