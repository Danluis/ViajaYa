using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using ViajaYa.Data;
using ViajaYa.Models;

namespace ViajaYa.Services;

public class ReservaHotelService : IServiceResult<ReservaHotel, int>
{
    private readonly IDbContextFactory<ApplicationDbContext> _factory;

    private const string EstadoCancelada = "Cancelada";

    public ReservaHotelService(IDbContextFactory<ApplicationDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<Result<List<ReservaHotel>>> GetList(Expression<Func<ReservaHotel, bool>> filtro)
    {
        using var context = await _factory.CreateDbContextAsync();

        var lista = await context.ReservaHoteles
            .Include(r => r.Cliente)
            .Include(r => r.Agente)
            .Include(r => r.Detalles)
                .ThenInclude(d => d.Hotel)
            .Where(filtro)
            .ToListAsync();

        return Result.Success(lista);
    }

    public async Task<Result<ReservaHotel?>> Buscar(int id)
    {
        using var context = await _factory.CreateDbContextAsync();

        var resultado = await context.ReservaHoteles
            .Include(r => r.Cliente)
            .Include(r => r.Agente)
            .Include(r => r.Detalles)
                .ThenInclude(d => d.Hotel)
            .FirstOrDefaultAsync(r => r.ReservaHotelId == id);

        return Result.Success(resultado);
    }

    public async Task<Result> Guardar(ReservaHotel entidad)
    {
        if (entidad.Detalles.Count == 0)
            return Result.Failure(new Error("SinDetalles", "Debe agregar al menos un hotel a la reserva"));

        try
        {
            using var context = await _factory.CreateDbContextAsync();

            bool nuevaReserva = entidad.ReservaHotelId == 0;
            bool nuevaCancelada = EsCancelada(entidad.Estado);

            if (nuevaReserva)
            {
                if (!nuevaCancelada)
                {
                    var resultadoValidacion = await DescontarHabitaciones(
                        context, entidad.Detalles);

                    if (resultadoValidacion.HasValue)
                    {
                        return Result.Failure(resultadoValidacion.Value);
                    }
                }

                entidad.Cliente = null;
                entidad.Agente = null;

                foreach (var detalle in entidad.Detalles)
                {
                    detalle.Hotel = null;
                }

                context.ReservaHoteles.Add(entidad);
            }
            else
            {
                var reservaExistente = await context.ReservaHoteles
                    .Include(r => r.Detalles)
                    .FirstOrDefaultAsync(r => r.ReservaHotelId == entidad.ReservaHotelId);

                if (reservaExistente == null)
                {
                    return Result.Failure(
                        new Error("NoEncontrado", "La reserva no existe"));
                }

                bool anteriorCancelada = EsCancelada(reservaExistente.Estado);

                // Devolver las habitaciones de la reserva anterior si estaba activa.
                if (!anteriorCancelada)
                {
                    await DevolverHabitaciones(context, reservaExistente.Detalles);
                }

                // Descontar las habitaciones nuevas si la reserva no esta cancelada.
                if (!nuevaCancelada)
                {
                    var resultadoValidacion = await DescontarHabitaciones(
                        context, entidad.Detalles);

                    if (resultadoValidacion.HasValue)
                    {
                        return Result.Failure(resultadoValidacion.Value);
                    }
                }

                foreach (var detalle in entidad.Detalles)
                {
                    detalle.Hotel = null;
                    detalle.ReservaHotel = null;
                    detalle.DetalleId = 0;
                }

                context.DetalleReservaHoteles.RemoveRange(reservaExistente.Detalles);

                reservaExistente.ClienteId = entidad.ClienteId;
                reservaExistente.AgenteId = entidad.AgenteId;
                reservaExistente.FechaReserva = entidad.FechaReserva;
                reservaExistente.Estado = entidad.Estado;
                reservaExistente.Detalles = entidad.Detalles;
            }

            await context.SaveChangesAsync();

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("ErrorGuardar", ex.Message));
        }
    }

    public async Task<Result> Eliminar(int id)
    {
        try
        {
            using var context = await _factory.CreateDbContextAsync();

            var entidad = await context.ReservaHoteles
                .Include(r => r.Detalles)
                .FirstOrDefaultAsync(r => r.ReservaHotelId == id);

            if (entidad == null)
            {
                return Result.Failure(
                    new Error("NoEncontrado", "La reserva no existe"));
            }

            // Si ya estaba cancelada, sus habitaciones fueron devueltas.
            if (!EsCancelada(entidad.Estado))
            {
                await DevolverHabitaciones(context, entidad.Detalles);
            }

            context.ReservaHoteles.Remove(entidad);

            await context.SaveChangesAsync();

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("ErrorEliminar", ex.Message));
        }
    }

    public async Task<Result> CancelarAsync(int id)
    {
        try
        {
            using var context = await _factory.CreateDbContextAsync();

            var entidad = await context.ReservaHoteles
                .Include(r => r.Detalles)
                .FirstOrDefaultAsync(r => r.ReservaHotelId == id);

            if (entidad == null)
                return Result.Failure(new Error("NoEncontrado", "La reserva no existe"));

            if (EsCancelada(entidad.Estado))
                return Result.Failure(new Error("YaCancelada", "La reserva ya estaba cancelada"));

            await DevolverHabitaciones(context, entidad.Detalles);

            entidad.Estado = EstadoCancelada;

            await context.SaveChangesAsync();

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("ErrorCancelar", ex.Message));
        }
    }

    private static bool EsCancelada(string? estado)
    {
        return string.Equals(
            estado?.Trim(),
            EstadoCancelada,
            StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<Error?> DescontarHabitaciones(
        ApplicationDbContext context,
        List<DetalleReservaHotel> detalles)
    {
        foreach (var detalle in detalles)
        {
            if (detalle.CantidadHabitaciones <= 0)
            {
                return new Error(
                    "CantidadInvalida",
                    "La cantidad de habitaciones debe ser mayor que cero");
            }

            var hotel = await context.Hoteles
                .FirstOrDefaultAsync(h => h.HotelId == detalle.HotelId);

            if (hotel == null)
            {
                return new Error(
                    "HotelNoEncontrado",
                    "Uno de los hoteles seleccionados no existe");
            }

            if (hotel.HabitacionesDisponibles < detalle.CantidadHabitaciones)
            {
                return new Error(
                    "SinDisponibilidad",
                    $"El hotel {hotel.Nombre} no tiene suficientes habitaciones disponibles");
            }

            hotel.HabitacionesDisponibles -= detalle.CantidadHabitaciones;
        }

        return null;
    }

    private static async Task DevolverHabitaciones(
        ApplicationDbContext context,
        List<DetalleReservaHotel> detalles)
    {
        foreach (var detalle in detalles)
        {
            var hotel = await context.Hoteles
                .FirstOrDefaultAsync(h => h.HotelId == detalle.HotelId);

            if (hotel != null)
            {
                hotel.HabitacionesDisponibles += detalle.CantidadHabitaciones;
            }
        }
    }
}
