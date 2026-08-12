using Microsoft.AspNetCore.Http;

namespace ValidadorDocumentosIA.Models;

public class CargarPlantillaViewModel
{
    public string Nombre { get; set; } = string.Empty;
    public IFormFile? ArchivoPlantilla { get; set; }
}
