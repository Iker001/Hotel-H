using Microsoft.EntityFrameworkCore;
using HotelHub.Web.Data;
using HotelHub.Web.Models;
using HotelHub.Web.Interfaces;

namespace HotelHub.Web.Services
{
    public class ReservaService : IReservaService
    {
        private readonly ApplicationDbContext _context;

        public ReservaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> VerificarDisponibilidadAsync(int habitacionId, DateTime entrada, DateTime salida)
        {
            // Regla: No se puede reservar una habitación ocupada (traslape de fechas)
            var ocupada = await _context.Reservas
                .AnyAsync(r => r.HabitacionId == habitacionId &&
                               r.Estado != "Cancelada" &&
                               ((entrada >= r.FechaEntrada && entrada < r.FechaSalida) ||
                                (salida > r.FechaEntrada && salida <= r.FechaSalida) ||
                                (r.FechaEntrada >= entrada && r.FechaEntrada < salida)));

            return !ocupada;
        }

        public decimal CalcularMontoTotal(decimal precioBase, DateTime entrada, DateTime salida)
        {
            // Regla: Una reserva tiene fecha de entrada y salida (mínimo 1 noche)
            var noches = (salida - entrada).Days;
            if (noches <= 0) noches = 1;

            // Regla: El precio varía según el tipo de habitación (precioBase viene del TipoHabitacion)
            return precioBase * noches;
        }

        public async Task<Reserva> CrearReservaAsync(Reserva reserva)
        {
            // PostgreSQL requiere que los DateTime sean UTC para columnas 'timestamp with time zone'
            reserva.FechaEntrada = DateTime.SpecifyKind(reserva.FechaEntrada, DateTimeKind.Utc);
            reserva.FechaSalida = DateTime.SpecifyKind(reserva.FechaSalida, DateTimeKind.Utc);

            // 1. Validar fechas
            if (reserva.FechaSalida <= reserva.FechaEntrada)
                throw new Exception("La fecha de salida debe ser posterior a la de entrada.");

            // 2. Verificar disponibilidad
            if (!await VerificarDisponibilidadAsync(reserva.HabitacionId, reserva.FechaEntrada, reserva.FechaSalida))
                throw new Exception("La habitación no está disponible para estas fechas.");

            // 3. Calcular Total
            var habitacion = await _context.Habitaciones
                .Include(h => h.TipoHabitacion)
                .FirstOrDefaultAsync(h => h.Id == reserva.HabitacionId);

            reserva.Total = CalcularMontoTotal(habitacion.TipoHabitacion.PrecioBase, reserva.FechaEntrada, reserva.FechaSalida);
            reserva.Estado = "Confirmada";

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            return reserva;
        }

        public async Task<bool> CancelarReservaAsync(int reservaId)
        {
            var reserva = await _context.Reservas.FindAsync(reservaId);
            if (reserva == null) return false;

            // Regla: Cancelaciones pueden tener penalización (ej. 20% si es muy tarde)
            var horasParaEntrada = (reserva.FechaEntrada - DateTime.UtcNow).TotalHours;
            if (horasParaEntrada < 48 && horasParaEntrada > 0)
            {
                // Aplicar penalización lógica o marcar para el pago
                reserva.Total = reserva.Total * 0.20m; // Penalización del 20%
            }

            reserva.Estado = "Cancelada";
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
