using decanet.Models;
namespace decanet.Service;
public class DecaService {
    public async Task<string> CreateQrCode(Deca d){
        // file pdf url /storage/userId/year/month/userId-numberDeca/XXXXXXXXXX-userId-numberDeca.png
        return Task.FromResult("");
    }

    public async Task<string> CreatePdf(Deca d) {
        // file pdf url /storage/userId/year/month/userId-numberDeca/XXXXXXXXXX-userId-numberDeca.pdf
        return Task.FromResult("");
    }

    private static Task<bool> FileExist(string fileUrl){
        return Task.FromResult(false);
    }
}