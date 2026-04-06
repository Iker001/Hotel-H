using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HotelHub.Web.Data;
using HotelHub.Web.Models;

namespace HotelHub.Web.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var totalReservas = await _context.Reservas.CountAsync();
            var habitacionesLibres = await _context.Habitaciones.CountAsync(h => h.Estado == "Disponible");
            var totalClientes = await _context.Clientes.CountAsync();

            var ultimasReservas = await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Habitacion)
                .OrderByDescending(r => r.FechaCreacion)
                .Take(5)
                .ToListAsync();

            ViewBag.TotalReservas = totalReservas;
            ViewBag.HabitacionesLibres = habitacionesLibres;
            ViewBag.TotalClientes = totalClientes;

            return View(ultimasReservas);
        }
    }
}
