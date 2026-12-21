using decanet.Models;
using QRCoder;
namespace decanet.Service;
public class DecaService {
    private readonly IWebHostEnvironment _env;
    public DecaService(IWebHostEnvironment env){
        _env = env;
    }

    public string CreatePdfUrl(Deca d) {
        // file pdf url https://deca.runasp.net/storage/userId/year/year_month_day_userId_numberDeca_idDeca.pdf
        var date = d.CreatedAt ?? DateOnly.FromDateTime(DateTime.Now);
        // Carpeta relativa dentro de wwwroot
        string relativeFolder = Path.Combine("storage", d.UserId.ToString(), date.Year.ToString());
        // Ruta física de wwwroot
        // Ruta física del servidor
        string webRoot = _env.WebRootPath;
        // Crear carpeta física
        string fullFolder = Path.Combine(webRoot, relativeFolder);
        Directory.CreateDirectory(fullFolder);
        // Nombre del archivo PDF
        string fileName = $"{date:YYMMdd}_{d.UserId}_{d.DecaNum}_{d.Id}.pdf";
        // Construir URL pública
        string relativeUrl = $"{relativeFolder.Replace('\\', '/')}/{fileName}";
        return relativeUrl; // https://deca.runasp.net/relativeUrl
    }

    public async Task<string> CreateQrCode(string pdfUrl){
        string qrUrl = Path.ChangeExtension(pdfUrl, ".png");
        // Obtener la raíz pública de ASP.NET Core
        string webRoot = _env.WebRootPath;
        // Obtener ruta relativa del PNG
        var uri = new Uri(qrUrl);
        string relativePath = uri.AbsolutePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        // Construir ruta física
        string fullFilePath = Path.Combine(webRoot, relativePath);
        // Asegurar que existe la carpeta
        Directory.CreateDirectory(Path.GetDirectoryName(fullFilePath)!);
        // 5. Generar QR codificando la URL ORIGINAL del PDF
        using var qrData     = QRCodeGenerator.GenerateQrCode(pdfUrl, QRCodeGenerator.ECCLevel.Q);
        using var qrRenderer = new PngByteQRCode(qrData);
        byte[] qrBytes       = qrRenderer.GetGraphic(11);
        // 6. Guardar PNG
        await File.WriteAllBytesAsync(fullFilePath, qrBytes);
        // 7. Devolver URL pública del PNG
        return qrUrl;
    }

    public async Task<string> CreatePdf(Deca d) {
        
        return "";
    }

    private static async Task<bool> FileExist(string fileUrl){
        
        return false;
    }
}