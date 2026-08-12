namespace ValidadorDocumentosIA.Services;

public interface IOcrService
{
    Task<string> ExtraerTextoAsync(byte[] pdfBytes);
}