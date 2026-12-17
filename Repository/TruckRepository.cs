using System.Security.Claims;
using decanet.Data;
using decanet.Models;
using Microsoft.EntityFrameworkCore;
namespace decanet.Repository;
public class TruckRepository{
    private readonly DeCaDbContext _context;

    public TruckRepository (DeCaDbContext context) {
        _context = context;
    }

    public async Task<object?> SaveTruckData(List<TruckRequest?> trucks, ClaimsPrincipal cp){


        var userIdCP = int.Parse(cp.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var emailCP  = cp.FindFirstValue(ClaimTypes.Email);
        
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userIdCP && u.Email == emailCP);

        if(user != null && trucks != null && trucks.Count > 0){
            foreach(var truck in trucks) {
                if(truck == null || string.IsNullOrWhiteSpace(truck.Truck)) continue;

                var TruckVal   = truck.Truck!.Trim().ToUpperInvariant();
                var TrailerVal = truck.Trailer?.Trim().ToUpperInvariant() ?? "";
                
                if(truck.Id == null){
                    var existTruck = await _context.Trucks.FirstOrDefaultAsync(t => t.UserId == userIdCP && t.TruckCode == TruckVal && t.TrailerCode == TrailerVal);
                    if(existTruck == null) {
                        var newTruckLine = new Truck{UserId=userIdCP, TruckCode=TruckVal, TrailerCode=TrailerVal};
                        _context.Add(newTruckLine);
                    }    
                } else {
                    var updateTruck = await _context.Trucks.FirstOrDefaultAsync(t => t.UserId == userIdCP && t.Id == truck.Id);
                    if(updateTruck != null) {
                        updateTruck.TruckCode=TruckVal;
                        updateTruck.TrailerCode=TrailerVal;   
                    }
                }
            }
            await _context.SaveChangesAsync();
        }

        var result = await UserRepository.returnUser(_context, userIdCP, emailCP!);
        return new {
            requests = trucks,
            result   = result
        };
    }


    public async Task<object?> DeleteTruckLine(ClaimsPrincipal cp, int? lineId){
        var userIdCP = int.Parse(cp.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await _context.Trucks.Where(t => t.UserId == userIdCP && t.Id == lineId).ExecuteDeleteAsync();
        return new {
            lineId = lineId,
            UserId = userIdCP
        };
    }
}