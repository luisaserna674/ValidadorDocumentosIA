namespace ValidadorDocumentosIA.Models;

public class PlantillaDocumento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;          // ej. "Certificado de notas oficial"
    public string NombreArchivoOriginal { get; set; } = string.Empty;
    public string EstructuraExtraida { get; set; } = string.Empty; // texto/estructura extraída por Document Intelligence
    public DateTime FechaCarga { get; set; } = DateTime.UtcNow;

    public List<DocumentoPersona> DocumentosValidados { get; set; } = new();
}