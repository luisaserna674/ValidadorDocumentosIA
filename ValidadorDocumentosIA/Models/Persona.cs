using System.ComponentModel.DataAnnotations;

namespace ValidadorDocumentosIA.Models;

public class Persona
{
    public int Id { get; set; }

    [Required, Display(Name = "Nombres")]
    public string Nombres { get; set; } = string.Empty;

    [Required, Display(Name = "Apellidos")]
    public string Apellidos { get; set; } = string.Empty;

    [Required, Display(Name = "Número de identificación")]
    public string NumeroIdentificacion { get; set; } = string.Empty;

    [DataType(DataType.Date), Display(Name = "Fecha de nacimiento")]
    public DateTime? FechaNacimiento { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    public List<DocumentoPersona> Documentos { get; set; } = new();
}