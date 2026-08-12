namespace ValidadorDocumentosIA.Models;

public class DocumentoPersona
{
    public int Id { get; set; }

    public int PersonaId { get; set; }
    public Persona? Persona { get; set; }

    public int PlantillaId { get; set; }
    public PlantillaDocumento? Plantilla { get; set; }

    public string NombreArchivoOriginal { get; set; } = string.Empty;
    public string TextoExtraido { get; set; } = string.Empty;
    public DateTime FechaCarga { get; set; } = DateTime.UtcNow;

    // Resultado serializado de la última validación (JSON de ResultadoValidacion)
    public string? ResultadoValidacionJson { get; set; }
}