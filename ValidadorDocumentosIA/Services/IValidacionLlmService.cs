using ValidadorDocumentosIA.Models;

namespace ValidadorDocumentosIA.Services;

public interface IValidacionLlmService
{
    Task<ResultadoValidacion> CompararAsync(
        string textoPlantilla,
        string textoDocumentoPersona,
        Persona persona);
}