using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
namespace decanet.Service;

public class DownloadFile {
    private readonly IWebHostEnvironment _env;
    public DownloadFile(IWebHostEnvironment env){
        _env = env;
    }
    public IResult Download(int userId, int year, string fileName){
        if (string.IsNullOrWhiteSpace(fileName) || fileName != Path.GetFileName(fileName) || fileName.Contains('/') || fileName.Contains('\\')){
            return Results.BadRequest();
        }

        string filePath = Path.Combine(_env.WebRootPath, "storage", userId.ToString(), year.ToString(), fileName);

        if (!File.Exists(filePath)) return Results.NotFound();

        return Results.File(filePath, "application/octet-stream", fileName);
    } 
}