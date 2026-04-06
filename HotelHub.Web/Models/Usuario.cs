using System.ComponentModel.DataAnnotations;

namespace HotelHub.Web.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(50)]
        public string Apellido { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Contrasena { get; set; } // En producción, esto debe ser un hash

        [Required]
        public string Rol { get; set; } // Ej: "Administrador", "Empleado"

        public bool Activo { get; set; } = true;
    }
}
