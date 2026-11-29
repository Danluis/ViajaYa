using QuestPDF.Fluent;

namespace ViajaYa.Services.Reportes;

public class ReporteService
{
    public byte[] GenerarPdf(string titulo, List<string> encabezados, List<string[]> filas)
    {
        var documento = new TablaReporteDocument(titulo, encabezados, filas);
        return documento.GeneratePdf();
    }
}
