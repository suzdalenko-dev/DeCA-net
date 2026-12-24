using decanet.Models;
using System.Globalization;
using System.Text.Json;
using decanet.Models;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace decanet.Service;

public class DecaService
{
    private readonly IWebHostEnvironment _env;
    public DecaService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public List<string> CreatePdfUrl(Deca d)
    {
        // file pdf url https://deca.runasp.net/storage/userId/year/year_month_day_userId_numberDeca_idDeca.pdf
        var date = DateOnly.FromDateTime(DateTime.Now);
        string relativeFolder = Path.Combine("storage", d.UserId.ToString(), date.Year.ToString());
        string webRoot = _env.WebRootPath;
        string fullFolder = Path.Combine(webRoot, relativeFolder);
        Directory.CreateDirectory(fullFolder);
        string fileName = $"{date:yyyyMMdd}_{d.UserId}_{d.TruckId}_{d.DecaNum}_{d.Id}.pdf";
        string relativeUrl = $"{relativeFolder.Replace('\\', '/')}/{fileName}";
        return [
            $"https://deca.runasp.net/{relativeUrl}",   // [0] URL completa
            relativeUrl                                 // [1] Ruta relativa
        ];
    }

    public async Task<string> CreateQrCode(string pdfUrl)
    {
        string qrUrl = Path.ChangeExtension(pdfUrl, ".png");
        string webRoot = _env.WebRootPath;
        var uri = new Uri(qrUrl);
        string relativePath = uri.AbsolutePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        string fullFilePath = Path.Combine(webRoot, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullFilePath)!);
        using var qrData = QRCodeGenerator.GenerateQrCode(pdfUrl, QRCodeGenerator.ECCLevel.Q);
        using var qrRenderer = new PngByteQRCode(qrData);
        byte[] qrBytes = qrRenderer.GetGraphic(11);
        await File.WriteAllBytesAsync(fullFilePath, qrBytes);
        return qrUrl;
    }

    public async Task<string> CreatePdf(Deca d)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        // 1. Obtener la ruta física del PDF
        string webRoot = _env.WebRootPath;
        string relativePath = d.DecaUrl!.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        string pdfPath = Path.Combine(webRoot, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(pdfPath)!);

        // 2. Obtener el PNG del QR a partir de la ruta del PDF
        string qrPath = Path.ChangeExtension(pdfPath, ".png");

        if (!File.Exists(qrPath))
            throw new FileNotFoundException("No existe el archivo QR.", qrPath);

        byte[] qrBytes = await File.ReadAllBytesAsync(qrPath);


        // 3. Leer los JSON almacenados en Deca
        static JsonElement ReadObject(string? json)
        {
            using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json);
            return doc.RootElement.Clone();
        }

        static JsonElement[] ReadArray(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return [];
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array) return [];
            return doc.RootElement.EnumerateArray().Select(x => x.Clone()).ToArray();
        }

        static string ReadValue(JsonElement element, string property)
        {
            if (element.ValueKind != JsonValueKind.Object) return "—";
            foreach (var item in element.EnumerateObject())
            {
                if (string.Equals(item.Name, property, StringComparison.OrdinalIgnoreCase))
                {
                    return item.Value.ValueKind == JsonValueKind.Null ? "—" : item.Value.ToString();
                }
            }
            return "—";
        }

        static string FormatWeight(JsonElement operation)
        {
            string value = ReadValue(operation, "weightkg");
            if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal weight))
            {
                return weight.ToString("N2", CultureInfo.GetCultureInfo("es-ES")) + " kg";
            }
            return "—";
        }

        static decimal GetWeight(JsonElement operation)
        {
            string value = ReadValue(operation, "weightkg");
            return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal weight) ? weight : 0;
        }


        var carrier = ReadObject(d.Carrier);
        var shipper = ReadObject(d.Shipper);
        var truck = ReadObject(d.TruckData);

        var pickups = ReadArray(d.Pickups);
        var deliveries = ReadArray(d.Deliveries);

        const float qrSize       = 88f;
        const float footerHeight = 108f;
        // 4. Crear el documento PDF
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(22);

                page.DefaultTextStyle(x =>
                    x.FontSize(9).FontColor(Colors.Grey.Darken4)
                );


                // CABECERA
                page.Header().PaddingBottom(10).Column(column =>
                {
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Column(left =>
                        {
                            left.Item()
                                .Text("DECA")
                                .FontSize(25)
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);

                            left.Item()
                                .Text("DOCUMENTO DE TRANSPORTE")
                                .FontSize(8)
                                .FontColor(Colors.Grey.Darken1);
                        });

                        row.AutoItem().AlignRight().Column(right =>
                        {
                            right.Item()
                                .Text($"N.º {d.DecaNum}")
                                .FontSize(14)
                                .Bold();

                            right.Item()
                                .Text($"Registro: {d.Id}")
                                .FontSize(8);
                        });
                    });

                    column.Item()
                        .PaddingTop(8)
                        .Height(1)
                        .Background(Colors.Grey.Lighten2);
                });


                // CONTENIDO
                page.Content().PaddingVertical(10).Column(column =>
                {
                    column.Spacing(12);


                    // FECHAS
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Border(1)
                            .BorderColor(Colors.Grey.Lighten2)
                            .Padding(9).Column(c =>
                            {
                                c.Item().Text("FECHA DE CREACIÓN").FontSize(7).Bold();

                                c.Item().PaddingTop(4)
                                    .Text(d.CreatedAt?.ToString("dd/MM/yyyy") ?? "—")
                                    .FontSize(12).Bold();
                            });

                        row.ConstantItem(10);

                        row.RelativeItem().Border(1)
                            .BorderColor(Colors.Grey.Lighten2)
                            .Padding(9).Column(c =>
                            {
                                c.Item().Text("FECHA DE TRANSPORTE").FontSize(7).Bold();

                                c.Item().PaddingTop(4)
                                    .Text(d.TransportDate?.ToString("dd/MM/yyyy") ?? "—")
                                    .FontSize(12).Bold();
                            });
                    });


                    // EMPRESAS
                    column.Item().Text("PARTES DEL TRANSPORTE")
                        .FontSize(10).Bold().FontColor(Colors.Blue.Darken2);

                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Border(1)
                            .BorderColor(Colors.Grey.Lighten2)
                            .Padding(9).Column(c =>
                            {
                                c.Item().Text("TRANSPORTISTA EFECTIVO")
                                    .FontSize(8).Bold().FontColor(Colors.Blue.Darken2);

                                c.Item().PaddingTop(5).Text(ReadValue(carrier, "name")).Bold();

                                c.Item().Text($"NIF/CIF: {ReadValue(carrier, "taxid")}");
                                c.Item().Text($"País: {ReadValue(carrier, "country")}");
                                c.Item().Text($"Dirección: {ReadValue(carrier, "address")}");
                            });

                        row.ConstantItem(10);

                        row.RelativeItem().Border(1)
                            .BorderColor(Colors.Grey.Lighten2)
                            .Padding(9).Column(c =>
                            {
                                c.Item().Text("CARGADOR / CONTRATISTA")
                                    .FontSize(8).Bold().FontColor(Colors.Blue.Darken2);

                                c.Item().PaddingTop(5).Text(ReadValue(shipper, "name")).Bold();

                                c.Item().Text($"NIF/CIF: {ReadValue(shipper, "taxid")}");
                                c.Item().Text($"País: {ReadValue(shipper, "country")}");
                                c.Item().Text($"Dirección: {ReadValue(shipper, "address")}");
                            });
                    });


                    // VEHÍCULO
                    column.Item().Text("VEHÍCULO")
                        .FontSize(10).Bold().FontColor(Colors.Blue.Darken2);

                    column.Item().Border(1)
                        .BorderColor(Colors.Grey.Lighten2)
                        .Padding(9).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("TRACTORA").FontSize(7).Bold();
                                c.Item().PaddingTop(4).Text(ReadValue(truck, "truck")).FontSize(12).Bold();
                            });

                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("REMOLQUE").FontSize(7).Bold();
                                c.Item().PaddingTop(4).Text(ReadValue(truck, "trailer")).FontSize(12).Bold();
                            });
                        });


                    // MÉTODO LOCAL PARA TABLAS DE OPERACIONES
                    void AddOperations(string title, JsonElement[] operations)
                    {
                        column.Item().Text(title)
                            .FontSize(10).Bold().FontColor(Colors.Blue.Darken2);

                        if (operations.Length == 0)
                        {
                            column.Item().Text("No hay operaciones registradas.")
                                .Italic()
                                .FontColor(Colors.Grey.Darken1);

                            return;
                        }

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(30);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.ConstantColumn(80);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderCell).Text("N.º").Bold();
                                header.Cell().Element(HeaderCell).Text("DIRECCIÓN").Bold();
                                header.Cell().Element(HeaderCell).Text("MATERIAL").Bold();
                                header.Cell().Element(HeaderCell).AlignRight().Text("PESO").Bold();
                            });

                            for (int i = 0; i < operations.Length; i++)
                            {
                                var operation = operations[i];

                                string address = ReadValue(operation, "address");
                                string country = ReadValue(operation, "country");

                                string location = string.Join(", ",
                                    new[] { address, country }
                                    .Where(x => x != "—" && !string.IsNullOrWhiteSpace(x))
                                );

                                table.Cell().Element(BodyCell).Text((i + 1).ToString());

                                table.Cell().Element(BodyCell)
                                    .Text(string.IsNullOrEmpty(location) ? "—" : location);

                                table.Cell().Element(BodyCell)
                                    .Text(ReadValue(operation, "material"));

                                table.Cell().Element(BodyCell)
                                    .AlignRight()
                                    .Text(FormatWeight(operation));
                            }
                        });

                        decimal total = operations.Sum(GetWeight);

                        column.Item().AlignRight()
                            .Text($"Peso total: {total.ToString("N2", CultureInfo.GetCultureInfo("es-ES"))} kg")
                            .Bold();
                    }


                    static IContainer HeaderCell(IContainer c)
                    {
                        return c.Background(Colors.Grey.Lighten3)
                            .PaddingVertical(6).PaddingHorizontal(5);
                    }

                    static IContainer BodyCell(IContainer c)
                    {
                        return c.BorderBottom(0.5f)
                            .BorderColor(Colors.Grey.Lighten2)
                            .PaddingVertical(6).PaddingHorizontal(5);
                    }


                    // RECOGIDAS
                    AddOperations("RECOGIDAS", pickups);


                    // REPARTOS
                    AddOperations("REPARTOS", deliveries);


                    // OBSERVACIONES
                    column.Item().Text("OBSERVACIONES")
                        .FontSize(10).Bold().FontColor(Colors.Blue.Darken2);

                    column.Item().Border(1)
                        .BorderColor(Colors.Grey.Lighten2)
                        .Padding(9)
                        .Text(string.IsNullOrWhiteSpace(d.Observations)
                            ? "—"
                            : d.Observations);
                });


                // FOOTER CON QR
                // FOOTER CON QR
                page.Footer()
                    .Height(footerHeight)
                    .PaddingTop(8)
                    .BorderTop(1)
                    .BorderColor(Colors.Grey.Lighten2)
                    .Row(row =>
                    {
                        // QR GRANDE: 130 x 130
                        row.ConstantItem(qrSize)
                            .Height(qrSize)
                            .Image(qrBytes)
                            .FitArea();

                        // INFORMACIÓN DEL DOCUMENTO
                        row.RelativeItem()
                            .PaddingLeft(12)
                            .AlignMiddle()
                            .Column(c =>
                            {
                                c.Item()
                                    .Text("CONSULTA DIGITAL")
                                    .FontSize(9)
                                    .Bold()
                                    .FontColor(Colors.Blue.Darken2);

                                c.Item()
                                    .PaddingTop(5)
                                    .Text("Escanea el código QR para abrir el documento original.")
                                    .FontSize(8);

                                c.Item()
                                    .PaddingTop(5)
                                    .Text($"DECA n.º {d.DecaNum} · Registro {d.Id}")
                                    .FontSize(8)
                                    .FontColor(Colors.Grey.Darken1);
                            });

                        // NÚMERO DE PÁGINA
                        row.AutoItem()
                            .AlignBottom()
                            .Text(text =>
                            {
                                text.DefaultTextStyle(x => x.FontSize(8));
                                text.Span("Página ");
                                text.CurrentPageNumber();
                                text.Span(" / ");
                                text.TotalPages();
                            });
                    });
            });
        });


        // 5. Guardar PDF físicamente
        byte[] pdfBytes = document.GeneratePdf();
        await File.WriteAllBytesAsync(pdfPath, pdfBytes);
        return pdfPath;
    }

    public bool FileExist(Deca d)
    {
        if (string.IsNullOrWhiteSpace(d.DecaUrl)) return false;
        string webRoot = _env.WebRootPath;
        string relativePath = d.DecaUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        string pdfPath = Path.Combine(webRoot, relativePath);
        string qrPath = Path.ChangeExtension(pdfPath, ".png");
        return File.Exists(pdfPath) && File.Exists(qrPath) && new FileInfo(pdfPath).Length > 0 && new FileInfo(qrPath).Length > 0;
    }
}