using ValidadorDocumentosIA.Models;

namespace ValidadorDocumentosIA.Services;

public class ValidacionOrquestadorService
{
    private readonly IOcrService _ocrService;
    private readonly IValidacionLlmService _llmService;

    public ValidacionOrquestadorService(IOcrService ocrService, IValidacionLlmService llmService)
    {
        _ocrService = ocrService;
        _llmService = llmService;
    }

    public async Task<string> ExtraerEstructuraPlantillaAsync(byte[] pdfBytes)
        => await _ocrService.ExtraerTextoAsync(pdfBytes);

    public async Task<(string textoExtraido, ResultadoValidacion resultado)> ValidarDocumentoAsync(
        byte[] pdfBytes, string textoPlantilla, Persona persona)
    {
        var textoDocumento = await _ocrService.ExtraerTextoAsync(pdfBytes);
        var resultado = await _llmService.CompararAsync(textoPlantilla, textoDocumento, persona);
        return (textoDocumento, resultado);
    }
}