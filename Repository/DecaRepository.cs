using System.Security.Claims;
using System.Text.Json;
using decanet.Data;
using decanet.Models;
using Microsoft.EntityFrameworkCore;
using decanet.Service;
namespace decanet.Repository;

public class DecaRepository{
    private readonly DeCaDbContext _context;
    private readonly DecaService _decaservice;

    public DecaRepository(DeCaDbContext context, DecaService decaService){
        _context     = context;
        _decaservice = decaService;
    }
    public async Task<object?> CreateNewDeca(ClaimsPrincipal cp, DecaRequest decaRequest){   
        var userIdCP    = int.Parse(cp.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var emailCP     = cp.FindFirstValue(ClaimTypes.Email);
        var user        = await _context.Users.FirstOrDefaultAsync(u => u.Id == userIdCP && u.Email == emailCP);
        var numOldDesas = await _context.Decas.Where(d => d.UserId == userIdCP).MaxAsync(d => (int?)d.DecaNum) ?? 0;

        var deca = new Deca();

        deca.DecaNum       = numOldDesas + 1;   
        deca.UserId        = user!.Id;
        deca.CreatedAt     = decaRequest.CreatedAt;
        deca.TransportDate = decaRequest.TransportDate;
    
        // transportista
        deca.Carrier = JsonSerializer.Serialize(
            new { name = decaRequest.Carrier.Name, taxid = decaRequest.Carrier.TaxId, country = decaRequest.Carrier.Country, address = decaRequest.Carrier.Address }
        );

        // cargador/contratista
        deca.Shipper = JsonSerializer.Serialize(
            new { name = decaRequest.Shipper.Name, taxid = decaRequest.Shipper.TaxId, country = decaRequest.Shipper.Country, address = decaRequest.Shipper.Address }
        );
        
        // var truck      = await _context.Trucks.FindAsync(decaRequest.TruckId); .AsNoTracking()
        var truck      = await _context.Trucks.FirstOrDefaultAsync(t => t.Id == decaRequest.TruckId && t.UserId == userIdCP);
        deca.TruckId   = decaRequest.TruckId;
        deca.TruckData = JsonSerializer.Serialize(new { id = decaRequest.TruckId, truck = truck!.TruckCode, trailer = truck!.TrailerCode });

        // reparto
        var deliveries = new List<object>();
        foreach(var reparto in decaRequest.Deliveries){
            deliveries.Add(new {country=reparto.Country, address=reparto.Address, weightkg=reparto.WeightKg, material=reparto.Material});
        }
        deca.Deliveries = JsonSerializer.Serialize(deliveries);

        // reparto
        var pickups = new List<object>();
        foreach(var recogida in decaRequest.Pickups){
            pickups.Add(new {country=recogida.Country, address=recogida.Address, weightkg=recogida.WeightKg, material=recogida.Material});
        }
        deca.Pickups = JsonSerializer.Serialize(pickups);

        deca.Observations = decaRequest.Observations ?? "";

        _context.Decas.Add(deca);

        // 1. Guardar DECA para obtener Id
        await _context.SaveChangesAsync();
        // 2. Calcular URL pública del PDF
        var arrayLinks = _decaservice.CreatePdfUrl(deca);
        deca.DecaUrl   = arrayLinks[1];
        // 3. Crear QR codificando la URL del PDF
        var DecaQr = await _decaservice.CreateQrCode(arrayLinks[0]);
        Console.WriteLine( " " );
        Console.WriteLine( DecaQr );
        Console.WriteLine( " " );
        // 4. Crear físicamente el PDF e insertar el QR
        await _decaservice.CreatePdf(deca);
        // 5. Guardar las dos URL
        await _context.SaveChangesAsync();

        // 6. Comprobar que existen archivos qr y pdf, si no borrar la linea en Decas
        if (!_decaservice.FileExist(deca)) {
             _context.Remove(deca);
        } 

        return deca;
    }


    public async Task<object?> GetDecaById(ClaimsPrincipal cp, int decaId) {
        var userIdValue = cp.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdValue, out var userId)) { return null; }
        var deca = await _context.Decas.AsNoTracking().FirstOrDefaultAsync(d => d.Id == decaId && d.UserId == userId);
        return deca;
    }


    public async Task<object?> DeleteDeca(ClaimsPrincipal cp) {
        return null;
    }
}