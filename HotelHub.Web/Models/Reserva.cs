using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelHub.Web.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        [Required]
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        [Required]
        public int HabitacionId { get; set; }
        public Habitacion Habitacion { get; set; }

        [Required]
        public DateTime FechaEntrada { get; set; }

        [Required]
        public DateTime FechaSalida { get; set; }

        [Required]
        public string Estado { get; set; } // Ej: "Confirmada", "CheckIn", "CheckOut", "Cancelada"

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Relación con pagos
        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    }
}
