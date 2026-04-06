using HotelHub.Web.Models;

namespace HotelHub.Web.Interfaces
{
    public interface IReservaService
    {
        Task<bool> VerificarDisponibilidadAsync(int habitacionId, DateTime entrada, DateTime salida);
        decimal CalcularMontoTotal(decimal precioBase, DateTime entrada, DateTime salida);
        Task<Reserva> CrearReservaAsync(Reserva reserva);
        Task<bool> CancelarReservaAsync(int reservaId);
    }
}
