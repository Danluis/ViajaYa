using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViajaYa.Models;

public class ReservaVuelo
{
    [Key]
    public int ReservaVueloId { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un cliente")]
    public int ClienteId { get; set; }

    [ForeignKey(nameof(ClienteId))]
    public Cliente? Cliente { get; set; }

    // Opcional: cuando el cliente reserva por su cuenta, se asigna el
    // "Agente virtual" automaticamente (ver AgenteService.ObtenerOCrearAgenteVirtual).
    public int? AgenteId { get; set; }

    [ForeignKey(nameof(AgenteId))]
    public Agente? Agente { get; set; }

    [Required(ErrorMessage = "La fecha de reserva es obligatoria")]
    public DateTime FechaReserva { get; set; } = DateTime.Today;

    [Required]
    [StringLength(20)]
    public string Estado { get; set; } = "Confirmada";

    public List<DetalleReservaVuelo> Detalles { get; set; } = new();
}
