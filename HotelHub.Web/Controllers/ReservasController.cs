using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelHub.Web.Data;
using HotelHub.Web.Models;
using HotelHub.Web.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace HotelHub.Web.Controllers
{
    [Authorize]
    public class ReservasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IReservaService _reservaService;

        public ReservasController(ApplicationDbContext context, IReservaService reservaService)
        {
            _context = context;
            _reservaService = reservaService;
        }

        // GET: Reservas
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Reservas.Include(r => r.Cliente).Include(r => r.Habitacion);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Reservas/Create
        public IActionResult Create()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nombre");
            ViewData["HabitacionId"] = new SelectList(_context.Habitaciones.Where(h => h.Estado == "Disponible"), "Id", "Numero");
            
            var model = new Reserva
            {
                FechaEntrada = DateTime.Today,
                FechaSalida = DateTime.Today.AddDays(1)
            };

            return View(model);
        }

        // POST: Reservas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClienteId,HabitacionId,FechaEntrada,FechaSalida")] Reserva reserva)
        {
            try 
            {
                // Usamos el servicio para crear la reserva con todas las reglas de negocio
                await _reservaService.CrearReservaAsync(reserva);
                
                // Actualizar estado de la habitación
                var habitacion = await _context.Habitaciones.FindAsync(reserva.HabitacionId);
                if (habitacion != null)
                {
                    habitacion.Estado = "Ocupada";
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nombre", reserva.ClienteId);
            ViewData["HabitacionId"] = new SelectList(_context.Habitaciones.Where(h => h.Estado == "Disponible"), "Id", "Numero", reserva.HabitacionId);
            return View(reserva);
        }
    }
}
