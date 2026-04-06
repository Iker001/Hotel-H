using HotelHub.Web.Data;
using HotelHub.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelHub.Web.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(ApplicationDbContext context)
        {
            // Asegurarse de que la base de datos existe
            context.Database.EnsureCreated();

            // Verificar si ya hay usuarios
            if (context.Usuarios.Any())
            {
                return; // DB ya inicializada
            }

            var usuarios = new Usuario[]
            {
                new Usuario { 
                    Nombre = "Admin", 
                    Apellido = "Pruebas", 
                    Email = "adm@hotel.com", // El email será el usuario por ahora
                    Contrasena = "123456", 
                    Rol = "Administrador", 
                    Activo = true 
                },
                new Usuario { 
                    Nombre = "Recepcionista", 
                    Apellido = "Hotel", 
                    Email = "recep@hotel.com", 
                    Contrasena = "123456", 
                    Rol = "Recepcionista", 
                    Activo = true 
                }
            };

            foreach (var u in usuarios)
            {
                context.Usuarios.Add(u);
            }

            // Datos de prueba para Habitaciones
            if (!context.TiposHabitacion.Any())
            {
                var tipoSimple = new TipoHabitacion { Nombre = "Simple", Descripcion = "Cama individual, TV, WiFi", PrecioBase = 50.00m, Capacidad = 1 };
                var tipoDoble = new TipoHabitacion { Nombre = "Doble", Descripcion = "Dos camas individuales o una matrimonial", PrecioBase = 80.00m, Capacidad = 2 };
                
                context.TiposHabitacion.Add(tipoSimple);
                context.TiposHabitacion.Add(tipoDoble);
                await context.SaveChangesAsync();

                context.Habitaciones.Add(new Habitacion { Numero = "101", TipoHabitacionId = tipoSimple.Id, Estado = "Disponible" });
                context.Habitaciones.Add(new Habitacion { Numero = "102", TipoHabitacionId = tipoSimple.Id, Estado = "Disponible" });
                context.Habitaciones.Add(new Habitacion { Numero = "201", TipoHabitacionId = tipoDoble.Id, Estado = "Disponible" });
            }

            await context.SaveChangesAsync();
        }
    }
}
