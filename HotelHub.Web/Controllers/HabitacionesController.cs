using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelHub.Web.Data;
using HotelHub.Web.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace HotelHub.Web.Controllers
{
    [Authorize]
    public class HabitacionesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HabitacionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Habitaciones
        public async Task<IActionResult> Index()
        {
            var habitaciones = _context.Habitaciones.Include(h => h.TipoHabitacion);
            return View(await habitaciones.ToListAsync());
        }

        // GET: Habitaciones/Create
        public IActionResult Create()
        {
            ViewData["TipoHabitacionId"] = new SelectList(_context.TiposHabitacion, "Id", "Nombre");
            return View();
        }

        // POST: Habitaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Numero,TipoHabitacionId,Estado")] Habitacion habitacion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(habitacion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TipoHabitacionId"] = new SelectList(_context.TiposHabitacion, "Id", "Nombre", habitacion.TipoHabitacionId);
            return View(habitacion);
        }
    }
}
