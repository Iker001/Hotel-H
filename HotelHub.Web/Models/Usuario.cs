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
        public string Contrasena { get; set; } = null!;

        [Required]
        public string Rol { get; set; } = null!;

        public bool Activo { get; set; } = true;
    }
}
