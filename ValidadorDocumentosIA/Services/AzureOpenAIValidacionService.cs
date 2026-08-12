
using System.Text.Json;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Options;
using OpenAI.Chat;
using ValidadorDocumentosIA.Models;

namespace ValidadorDocumentosIA.Services;

public class AzureOpenAIOptions
{
    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string DeploymentName { get; set; } = string.Empty;
}

public class AzureOpenAIValidacionService : IValidacionLlmService
{
    private readonly ChatClient _chatClient;

    public AzureOpenAIValidacionService(IOptions<AzureOpenAIOptions> options)
    {
        var config = options.Value;

        AzureOpenAIClient azureClient = new(
            new Uri(config.Endpoint),
            new AzureKeyCredential(config.ApiKey));

        _chatClient = azureClient.GetChatClient(config.DeploymentName);
    }

    public async Task<ResultadoValidacion> CompararAsync(
        string textoPlantilla, string textoDocumentoPersona, Persona persona)
    {
        var datosPersona = new
        {
            persona.Nombres,
            persona.Apellidos,
            persona.NumeroIdentificacion,
            FechaNacimiento = persona.FechaNacimiento?.ToString("yyyy-MM-dd")
        };

        var systemPrompt = """
            Eres un validador de documentos institucionales. Recibirás:
            1) El texto de una PLANTILLA (documento de referencia con la estructura esperada),
            2) El texto extraído de un DOCUMENTO DE UNA PERSONA que debe validarse,
            3) Los DATOS REGISTRADOS de esa persona en el sistema.

            Tu tarea:
            A) Comparar la ESTRUCTURA del documento contra la plantilla: identifica las
               secciones/campos clave que debería tener el documento según la plantilla
               (encabezados, secciones, campos tipo "Nombre:", "Fecha:", sellos, firma, etc.)
               y evalúa si el documento de la persona las contiene.
            B) Comparar los DATOS del documento contra los datos registrados de la persona
               (nombre, identificación, fecha de nacimiento) y determinar si coinciden.
            C) Dar un veredicto general: APROBADO si estructura y datos coinciden con alta
               confianza; REVISION_MANUAL si hay dudas o coincidencias parciales;
               RECHAZADO si la estructura no corresponde a la plantilla o los datos no
               coinciden con la persona.

            Responde siguiendo estrictamente el esquema JSON solicitado.
            """;

        var userPrompt = $"""
            PLANTILLA (estructura esperada):
            {textoPlantilla}

            DOCUMENTO DE LA PERSONA (a validar):
            {textoDocumentoPersona}

            DATOS REGISTRADOS DE LA PERSONA:
            {JsonSerializer.Serialize(datosPersona)}
            """;

        ChatCompletionOptions chatOptions = new()
        {
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: "resultado_validacion",
                jsonSchema: BinaryData.FromBytes("""
                {
                  "type": "object",
                  "properties": {
                    "porcentajeCoincidenciaEstructura": { "type": "number" },
                    "estructura": {
                      "type": "array",
                      "items": {
                        "type": "object",
                        "properties": {
                          "seccion": { "type": "string" },
                          "presenteEnPlantilla": { "type": "boolean" },
                          "presenteEnDocumento": { "type": "boolean" },
                          "coincide": { "type": "boolean" },
                          "observacion": { "type": "string" }
                        },
                        "required": ["seccion", "presenteEnPlantilla", "presenteEnDocumento", "coincide", "observacion"],
                        "additionalProperties": false
                      }
                    },
                    "datosPersona": {
                      "type": "array",
                      "items": {
                        "type": "object",
                        "properties": {
                          "campo": { "type": "string" },
                          "valorEsperado": { "type": "string" },
                          "valorExtraidoDocumento": { "type": "string" },
                          "coincide": { "type": "boolean" },
                          "confianza": { "type": "number" },
                          "observacion": { "type": "string" }
                        },
                        "required": ["campo", "valorEsperado", "valorExtraidoDocumento", "coincide", "confianza", "observacion"],
                        "additionalProperties": false
                      }
                    },
                    "veredictoGeneral": { "type": "string", "enum": ["APROBADO", "REVISION_MANUAL", "RECHAZADO"] },
                    "resumen": { "type": "string" }
                  },
                  "required": ["porcentajeCoincidenciaEstructura", "estructura", "datosPersona", "veredictoGeneral", "resumen"],
                  "additionalProperties": false
                }
                """u8.ToArray()),
                jsonSchemaIsStrict: true)
        };

        List<ChatMessage> mensajes =
        [
            new SystemChatMessage(systemPrompt),
            new UserChatMessage(userPrompt)
        ];

        ChatCompletion completion = await _chatClient.CompleteChatAsync(mensajes, chatOptions);

        var json = completion.Content[0].Text;

        return JsonSerializer.Deserialize<ResultadoValidacion>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? new ResultadoValidacion { VeredictoGeneral = "REVISION_MANUAL", Resumen = "No se pudo interpretar la respuesta del modelo." };
    }
}