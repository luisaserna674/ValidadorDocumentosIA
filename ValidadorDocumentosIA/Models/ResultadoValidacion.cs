namespace ValidadorDocumentosIA.Models;

public class CampoEstructura
{
    public string Seccion { get; set; } = string.Empty;
    public bool PresenteEnPlantilla { get; set; }
    public bool PresenteEnDocumento { get; set; }
    public bool Coincide { get; set; }
    public string Observacion { get; set; } = string.Empty;
}

public class CampoDato
{
    public string Campo { get; set; } = string.Empty;
    public string ValorEsperado { get; set; } = string.Empty;   // dato registrado de la persona
    public string ValorExtraidoDocumento { get; set; } = string.Empty;
    public bool Coincide { get; set; }
    public double Confianza { get; set; }
    public string Observacion { get; set; } = string.Empty;
}

public class ResultadoValidacion
{
    public double PorcentajeCoincidenciaEstructura { get; set; }
    public List<CampoEstructura> Estructura { get; set; } = new();
    public List<CampoDato> DatosPersona { get; set; } = new();
    public string VeredictoGeneral { get; set; } = string.Empty; // APROBADO | REVISION_MANUAL | RECHAZADO
    public string Resumen { get; set; } = string.Empty;
}