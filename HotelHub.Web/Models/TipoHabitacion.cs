using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelHub.Web.Models
{
    public class TipoHabitacion
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = null!; // Ej: Simple, Doble, Suite

        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioBase { get; set; }

        [Required]
        public int Capacidad { get; set; }

        // Relación con habitaciones
        public ICollection<Habitacion> Habitaciones { get; set; } = new List<Habitacion>();
    }
}
