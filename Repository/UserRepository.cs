using decanet.Models;
using decanet.Data;
using Microsoft.EntityFrameworkCore;
using decanet.Service;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Runtime.InteropServices.Marshalling;
namespace decanet.Repository;

public class UserRepository{
    private readonly DeCaDbContext _context;
    private readonly EmailSender _emailSender;
    private readonly IConfiguration _configuration;

    public UserRepository(DeCaDbContext context, EmailSender emailSender, IConfiguration configuration){
        _context       = context;
        _emailSender   = emailSender;
        _configuration = configuration;
    }

    public async Task<object> GetUsersAsync() {
        var users = await _context.Users.AsNoTracking()
            .Select(u => new {
                Id = u.Id,
                Email = u.Email,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt,
                LoginNumber = u.LoginNumber
            })
            .Where(u => u.Id > 0)
            .OrderByDescending(u => u.Id)
            .ToListAsync();
        return users;
    }

    public async Task<object?> LoginWithEmailAsync(string email, string locate) {
        var token     = RandomNumberGenerator.GetString("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789", 32);
        var tokenHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null) {
            user = new User{Email = email, CreatedAt = DateTime.Now, LoginNumber = 0};
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        } 
    
        user.LastLoginAt = DateTime.Now;
        user.LoginNumber += 1;
        user.Token = tokenHash;
        user.TokenExpiresAt = DateTime.Now.AddMinutes(22);
        await _context.SaveChangesAsync();

        var link = $"{locate}#token={Uri.EscapeDataString(token)}";
        await _emailSender.SendLoginLinkAsync(email, link);

        user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        return user;
    }

    public async Task<object?> CreateJWT(string email, string token, string user_id){
        // 1. Search user by email
        // 2. Compare the token with the hash stored in the database
        // 3. Create a JWT valid for 22 days
        var _user_id = int.Parse(user_id);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == _user_id && u.Email == email);
        if(user == null) return new {message = "Usuario no encontrado", email = email}; 
        var tokenHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        if (user.Token != tokenHash) return new {message = "Token invalido", Token = user.Token, tokenHash = tokenHash}; 
        if (user.TokenExpiresAt == null || user.TokenExpiresAt <= DateTime.Now) return new {message = "Token caducado", TokenExpiresAt = user.TokenExpiresAt, dateTime = DateTime.Now}; 

        var key         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims      = new[]{new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Email, user.Email)};
        var jwtToken    = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddDays(22), signingCredentials: credentials);
        var jwt         = new JwtSecurityTokenHandler().WriteToken(jwtToken);

        user.Token = null;
        user.TokenExpiresAt = null;
        await _context.SaveChangesAsync();

        return new {
            id      = user.Id,
            email   = user.Email,
            jwt     = jwt,
            message = (string?) null
        };
    }

    private async Task<object> returnUser(int id, string email){
        var user = await _context.Users
            .Include(u => u.Trucks)
            .FirstOrDefaultAsync(u => u.Id == id && u.Email == email);
        return new {
            Email       = user!.Email,
            CompanyName = user.CompanyName,
            Country     = user.Country,
            TaxId       = user.TaxId,
            Address     = user.Address,
            userId      = user.Id,
            trucks      = user.Trucks.Select(t => new {t.Id, t.TruckCode, t.TrailerCode, t.UserId})
        };
    }

    public async Task<object?> SaveDataCompany(SaveCompanyRequest scRequest, ClaimsPrincipal cp){
        var userIdCP = cp.FindFirstValue(ClaimTypes.NameIdentifier);
        var emailCP  = cp.FindFirstValue(ClaimTypes.Email);
        if(int.Parse(userIdCP!) == int.Parse(scRequest.Id) && emailCP == scRequest.Email){
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == int.Parse(userIdCP!) && u.Email == emailCP);
            user!.CompanyName = scRequest.CompanyName.Trim();
            user.Country      = scRequest.Country.Trim();
            user.TaxId        = scRequest.TaxId.Trim();
            user.Address      = scRequest.Address.Trim();
            await _context.SaveChangesAsync();
            return await returnUser(int.Parse(userIdCP!), emailCP);
        }
        return null;
    }


    public async Task<object?> GetDataCompany(ClaimsPrincipal cp){
        var userIdCP = cp.FindFirstValue(ClaimTypes.NameIdentifier);
        var emailCP  = cp.FindFirstValue(ClaimTypes.Email);
        return await returnUser(int.Parse(userIdCP!), emailCP!);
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

        var result = await returnUser(userIdCP, emailCP!);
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

