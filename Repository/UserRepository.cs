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
    
    public IResult Empty() => Results.Ok(
        new { developer = "Alexey Suzdalenko was here"}
    );

    public async Task<IResult> GetUsersAsync() {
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
        return Results.Ok(new { users });
    }

    public async Task<IResult?> LoginWithEmailAsync(string email, string locate) {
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
        return Results.Ok(new { user });
    }

    public async Task<IResult> CreateJWT(string email, string token, string user_id){
        // 1. Search user by email
        // 2. Compare the token with the hash stored in the database
        // 3. Create a JWT valid for 22 days
        var _user_id = int.Parse(user_id);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == _user_id && u.Email == email);
        if(user == null) return  Results.Ok(new { user = new {message = "Usuario no encontrado", email = email}}); 
        var tokenHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        if (user.Token != tokenHash) return Results.Ok(new { user =  new {message = "Token invalido"}}); 
        if (user.TokenExpiresAt == null || user.TokenExpiresAt <= DateTime.Now) return Results.Ok(new { user = new {message = "Token caducado"}}); 

        var key         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims      = new[]{new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Email, user.Email)};
        var jwtToken    = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddDays(22), signingCredentials: credentials);
        var jwt         = new JwtSecurityTokenHandler().WriteToken(jwtToken);

        user.Token = null;
        user.TokenExpiresAt = null;
        await _context.SaveChangesAsync();

        return Results.Ok(new { user = new { id = user.Id, email = user.Email, jwt = jwt, message = (string?) null}});
    }

    public static async Task<object> returnUser(DeCaDbContext _context, int id, string email){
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

    public async Task<IResult?> SaveDataCompany(SaveCompanyRequest scRequest, ClaimsPrincipal cp){
        var userIdCP = cp.FindFirstValue(ClaimTypes.NameIdentifier);
        var emailCP  = cp.FindFirstValue(ClaimTypes.Email);
        if(int.Parse(userIdCP!) == int.Parse(scRequest.Id) && emailCP == scRequest.Email){
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == int.Parse(userIdCP!) && u.Email == emailCP);
            user!.CompanyName = scRequest.CompanyName.Trim();
            user.Country      = scRequest.Country.Trim();
            user.TaxId        = scRequest.TaxId.Trim();
            user.Address      = scRequest.Address.Trim();
            await _context.SaveChangesAsync();
            var u = await returnUser(_context, int.Parse(userIdCP!), emailCP);
            return Results.Ok(new { user = u });
        }
        return null;
    }


    public async Task<IResult> GetDataCompany(ClaimsPrincipal cp){
        var userIdCP = cp.FindFirstValue(ClaimTypes.NameIdentifier);
        var emailCP  = cp.FindFirstValue(ClaimTypes.Email);
        var u        = await returnUser(_context, int.Parse(userIdCP!), emailCP!);
        return Results.Ok(new { user = u });
    }


    



    






}

