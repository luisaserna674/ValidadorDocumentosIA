using Azure;
using Azure.AI.DocumentIntelligence;
using Microsoft.Extensions.Options;

namespace ValidadorDocumentosIA.Services;

public class AzureDocIntelligenceOptions
{
    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}

public class AzureDocIntelligenceService : IOcrService
{
    private readonly DocumentIntelligenceClient _client;

    public AzureDocIntelligenceService(IOptions<AzureDocIntelligenceOptions> options)
    {
        var config = options.Value;
        _client = new DocumentIntelligenceClient(
            new Uri(config.Endpoint),
            new AzureKeyCredential(config.ApiKey));
    }

    public async Task<string> ExtraerTextoAsync(byte[] pdfBytes)
    {
        using var stream = new MemoryStream(pdfBytes);

        var operation = await _client.AnalyzeDocumentAsync(
            WaitUntil.Completed,
            "prebuilt-layout",
            BinaryData.FromStream(stream));

        var resultado = operation.Value;
        return string.Join("\n", resultado.Paragraphs.Select(p => p.Content));
    }
}