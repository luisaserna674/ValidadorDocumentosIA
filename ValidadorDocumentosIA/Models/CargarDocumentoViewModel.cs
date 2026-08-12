namespace ValidadorDocumentosIA.Models;

public class CargarDocumentoViewModel
{
    public int PersonaId { get; set; }
    public int PlantillaId { get; set; }
    public IFormFile? ArchivoDocumento { get; set; }

    public List<Persona> PersonasDisponibles { get; set; } = new();
    public List<PlantillaDocumento> PlantillasDisponibles { get; set; } = new();
}