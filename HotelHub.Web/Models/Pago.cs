using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelHub.Web.Models
{
    public class Pago
    {
        public int Id { get; set; }

        [Required]
        public int ReservaId { get; set; }
        public Reserva Reserva { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        public DateTime FechaPago { get; set; } = DateTime.UtcNow;

        [Required]
        public string MetodoPago { get; set; } // Ej: "Tarjeta", "Efectivo", "Transferencia"
    }
}
