namespace decanet.Service;

public class DecaService {
    public async Task<string> CreateQrCode(Deca d){
        // file pdf url /storage/userId/year/month/userId-numberDeca/XXXXXXXXXX-userId-numberDeca.png
    }

    public async Task<string> CreatePdf(Deca d) {
        // file pdf url /storage/userId/year/month/userId-numberDeca/XXXXXXXXXX-userId-numberDeca.pdf
    
    }

    private static Task<bool> FileExist(string fileUrl){
        return false;
    }
}