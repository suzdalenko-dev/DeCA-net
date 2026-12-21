using decanet.Models;
using QRCoder;
namespace decanet.Service;
public class DecaService {
    private readonly IWebHostEnvironment _env;
    public DecaService(IWebHostEnvironment env){
        _env = env;
    }

    public List<string> CreatePdfUrl(Deca d) {
        // file pdf url https://deca.runasp.net/storage/userId/year/year_month_day_userId_numberDeca_idDeca.pdf
        var date              = DateOnly.FromDateTime(DateTime.Now);
        string relativeFolder = Path.Combine("storage", d.UserId.ToString(), date.Year.ToString());
        string webRoot        = _env.WebRootPath;
        string fullFolder     = Path.Combine(webRoot, relativeFolder);
        Directory.CreateDirectory(fullFolder);
        string fileName       = $"{date:yyyyMMdd}_{d.UserId}_{d.TruckId}_{d.DecaNum}_{d.Id}.pdf";
        string relativeUrl    = $"{relativeFolder.Replace('\\', '/')}/{fileName}";
        return [
            $"https://deca.runasp.net/{relativeUrl}",   // [0] URL completa
            relativeUrl                                 // [1] Ruta relativa
        ];
    }

    public async Task<string> CreateQrCode(string pdfUrl){
        string qrUrl         = Path.ChangeExtension(pdfUrl, ".png");
        string webRoot       = _env.WebRootPath;
        var uri              = new Uri(qrUrl);
        string relativePath  = uri.AbsolutePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        string fullFilePath  = Path.Combine(webRoot, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullFilePath)!);
        using var qrData     = QRCodeGenerator.GenerateQrCode(pdfUrl, QRCodeGenerator.ECCLevel.Q);
        using var qrRenderer = new PngByteQRCode(qrData);
        byte[] qrBytes       = qrRenderer.GetGraphic(11);
        await File.WriteAllBytesAsync(fullFilePath, qrBytes);
        return qrUrl;
    }

    public async Task<string> CreatePdf(Deca d) {
        
        return "";
    }

    private static async Task<bool> FileExist(string fileUrl){
        
        return false;
    }
}