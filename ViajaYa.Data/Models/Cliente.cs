using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ViajaYa.Data;

namespace ViajaYa.Models;

public class Cliente
{
    [Key]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "La cedula es obligatoria")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "La cedula debe tener exactamente 11 digitos, sin guiones ni espacios")]
    [StringLength(11)]
    public string Cedula { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El telefono es obligatorio")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "El telefono debe tener 10 digitos, sin guiones, espacios ni parentesis")]
    [StringLength(10)]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es obligatorio")]
    [EmailAddress(ErrorMessage = "Formato de email invalido")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    // Vincula este Cliente con la cuenta de Identity que lo creo al registrarse.
    // Nullable porque un Cliente creado por el admin manualmente puede no tener
    // una cuenta de usuario asociada.
    public string? ApplicationUserId { get; set; }

    [ForeignKey(nameof(ApplicationUserId))]
    public ApplicationUser? ApplicationUser { get; set; }
}
