using Microsoft.AspNetCore.Authorization;
using ViajaYa.Models;
using ViajaYa.Services;
using ViajaYa.Services.Reportes;

namespace ViajaYa.Endpoints;

public static class ReportesEndpoints
{
    public static void MapReportesEndpoints(this IEndpointRouteBuilder app)
    {
        var reportes = app.MapGroup("/Reportes")
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Administrador" });

        reportes.MapGet("/Aerolineas/Pdf", async (AerolineaService aerolineaService, ReporteService reporteService) =>
        {
            var resultado = await aerolineaService.GetList(a => true);
            var aerolineas = resultado.IsSuccess ? resultado.Value! : new List<Aerolinea>();

            var encabezados = new List<string> { "ID", "Nombre", "Pais" };

            var filas = aerolineas
                .Select(a => new[]
                {
                    a.AerolineaId.ToString(),
                    a.Nombre,
                    a.Pais
                })
                .ToList();

            var pdf = reporteService.GenerarPdf("Reporte de Aerolineas", encabezados, filas);

            return Results.File(pdf, "application/pdf", "reporte-aerolineas.pdf");
        });

        reportes.MapGet("/Agentes/Pdf", async (AgenteService agenteService, ReporteService reporteService) =>
        {
            var resultado = await agenteService.GetList(a => true);
            var agentes = resultado.IsSuccess ? resultado.Value! : new List<Agente>();

            var encabezados = new List<string> { "ID", "Nombre", "Codigo" };

            var filas = agentes
                .Select(a => new[]
                {
                    a.AgenteId.ToString(),
                    a.Nombre,
                    a.Codigo
                })
                .ToList();

            var pdf = reporteService.GenerarPdf("Reporte de Agentes", encabezados, filas);

            return Results.File(pdf, "application/pdf", "reporte-agentes.pdf");
        });

        reportes.MapGet("/Clientes/Pdf", async (ClienteService clienteService, ReporteService reporteService) =>
        {
            var resultado = await clienteService.GetList(c => true);
            var clientes = resultado.IsSuccess ? resultado.Value! : new List<Cliente>();

            var encabezados = new List<string> { "ID", "Cedula", "Nombre", "Telefono", "Correo electronico" };

            var filas = clientes
                .Select(c => new[]
                {
            c.ClienteId.ToString(),
            c.Cedula,
            c.Nombre,
            c.Telefono,
            c.Email
                })
                .ToList();

            var pdf = reporteService.GenerarPdf("Reporte de Clientes", encabezados, filas);

            return Results.File(pdf, "application/pdf", "reporte-clientes.pdf");
        });

        reportes.MapGet("/Destinos/Pdf", async (DestinoService destinoService, ReporteService reporteService) =>
        {
            var resultado = await destinoService.GetList(d => true);
            var destinos = resultado.IsSuccess ? resultado.Value! : new List<Destino>();

            var encabezados = new List<string> { "ID", "Ciudad", "Pais", "Descripcion" };

            var filas = destinos
                .Select(d => new[]
                {
            d.DestinoId.ToString(),
            d.Ciudad,
            d.Pais,
            d.Descripcion ?? ""
                })
                .ToList();

            var pdf = reporteService.GenerarPdf("Reporte de Destinos", encabezados, filas);

            return Results.File(pdf, "application/pdf", "reporte-destinos.pdf");
        });

        reportes.MapGet("/Hoteles/Pdf", async (HotelService hotelService, ReporteService reporteService) =>
        {
            var resultado = await hotelService.GetList(h => true);
            var hoteles = resultado.IsSuccess ? resultado.Value! : new List<Hotel>();

            var encabezados = new List<string> { "ID", "Nombre", "Direccion", "Destino", "Categoria", "Habitaciones", "Precio/Noche" };

            var filas = hoteles
                .Select(h => new[]
                {
            h.HotelId.ToString(),
            h.Nombre,
            h.Direccion,
            h.Destino is not null ? $"{h.Destino.Ciudad}, {h.Destino.Pais}" : "-",
            h.Categoria.ToString(),
            h.HabitacionesDisponibles.ToString(),
            h.PrecioPorNoche.ToString("C")
                })
                .ToList();

            var pdf = reporteService.GenerarPdf("Reporte de Hoteles", encabezados, filas);

            return Results.File(pdf, "application/pdf", "reporte-hoteles.pdf");
        });

        reportes.MapGet("/ReservaHoteles/Pdf", async (ReservaHotelService reservaHotelService, ReporteService reporteService) =>
        {
            var resultado = await reservaHotelService.GetList(r => true);
            var reservas = resultado.IsSuccess ? resultado.Value! : new List<ReservaHotel>();

            var encabezados = new List<string> { "ID", "Cliente", "Agente", "Fecha", "Estado", "Total" };

            var filas = reservas
                .Select(r => new[]
                {
            r.ReservaHotelId.ToString(),
            r.Cliente?.Nombre ?? "-",
            r.Agente?.Nombre ?? "-",
            r.FechaReserva.ToString("dd/MM/yyyy"),
            r.Estado,
            r.Detalles.Sum(d => d.CantidadHabitaciones * d.CantidadNoches * d.PrecioUnitario).ToString("C")
                })
                .ToList();

            var pdf = reporteService.GenerarPdf("Reporte de Reservas de Hotel", encabezados, filas);

            return Results.File(pdf, "application/pdf", "reporte-reservas-hotel.pdf");
        });

        reportes.MapGet("/ReservaVuelos/Pdf", async (ReservaVueloService reservaVueloService, ReporteService reporteService) =>
        {
            var resultado = await reservaVueloService.GetList(r => true);
            var reservas = resultado.IsSuccess ? resultado.Value! : new List<ReservaVuelo>();

            var encabezados = new List<string> { "ID", "Cliente", "Agente", "Fecha", "Estado", "Total" };

            var filas = reservas
                .Select(r => new[]
                {
            r.ReservaVueloId.ToString(),
            r.Cliente?.Nombre ?? "-",
            r.Agente?.Nombre ?? "-",
            r.FechaReserva.ToString("dd/MM/yyyy"),
            r.Estado,
            r.Detalles.Sum(d => d.CantidadAsientos * d.PrecioUnitario).ToString("C")
                })
                .ToList();

            var pdf = reporteService.GenerarPdf("Reporte de Reservas de Vuelo", encabezados, filas);

            return Results.File(pdf, "application/pdf", "reporte-reservas-vuelo.pdf");
        });

        reportes.MapGet("/Vuelos/Pdf", async (VueloService vueloService, ReporteService reporteService) =>
        {
            var resultado = await vueloService.GetList(v => true);
            var vuelos = resultado.IsSuccess ? resultado.Value! : new List<Vuelo>();

            var encabezados = new List<string> { "ID", "Numero", "Aerolinea", "Destino", "Salida", "Llegada", "Asientos", "Precio" };

            var filas = vuelos
                .Select(v => new[]
                {
            v.VueloId.ToString(),
            v.NumeroVuelo,
            v.Aerolinea?.Nombre ?? "-",
            v.Destino is not null ? $"{v.Destino.Ciudad}, {v.Destino.Pais}" : "-",
            v.FechaSalida.ToString("dd/MM/yyyy"),
            v.FechaLlegada.ToString("dd/MM/yyyy"),
            v.AsientosDisponibles.ToString(),
            v.Precio.ToString("C")
                })
                .ToList();

            var pdf = reporteService.GenerarPdf("Reporte de Vuelos", encabezados, filas);

            return Results.File(pdf, "application/pdf", "reporte-vuelos.pdf");
        });
    }
}