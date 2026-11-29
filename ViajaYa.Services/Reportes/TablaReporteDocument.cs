using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ViajaYa.Services.Reportes;

public class TablaReporteDocument : IDocument
{
    private readonly string _titulo;
    private readonly List<string> _encabezados;
    private readonly List<string?[]> _filas;

    public TablaReporteDocument(string titulo, List<string> encabezados, List<string?[]> filas)
    {
        _titulo = titulo;
        _encabezados = encabezados;
        _filas = filas;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Margin(30);
            page.Size(PageSizes.A4.Landscape());

            page.Header().Column(col =>
            {
                col.Item().Text("ViajaYa").FontSize(14).Bold().FontColor(Colors.Blue.Medium);
                col.Item().Text(_titulo).FontSize(18).Bold();
                col.Item().Text($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(9).FontColor(Colors.Grey.Medium);
                col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
            });

            page.Content().PaddingTop(10).Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    foreach (var _ in _encabezados)
                        columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    foreach (var encabezado in _encabezados)
                    {
                        header.Cell()
                            .Background(Colors.Blue.Darken1)
                            .Padding(5)
                            .Text(encabezado)
                            .FontColor(Colors.White)
                            .Bold();
                    }
                });

                foreach (var fila in _filas)
                {
                    foreach (var valor in fila)
                    {
                        table.Cell()
                            .BorderBottom(1)
                            .BorderColor(Colors.Grey.Lighten2)
                            .Padding(5)
                            .Text(valor ?? "-");
                    }
                }
            });

            page.Footer().AlignCenter().Text(x =>
            {
                x.Span("Pagina ");
                x.CurrentPageNumber();
                x.Span(" de ");
                x.TotalPages();
            });
        });
    }
}
