using decanet.Models;
using decanet.Data;
using Microsoft.EntityFrameworkCore;
using decanet.Service;
using System.Security.Cryptography;
using System.Text;
namespace decanet.Repository;

public class UserRepository
{
    private readonly DeCaDbContext _context;
    public UserRepository(DeCaDbContext context){
        _context = context;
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
        EmailSender emailSender = new EmailSender(new ConfigurationBuilder().AddUserSecrets<Program>().Build());
        var randomBytes = RandomNumberGenerator.GetBytes(32);
        var token = Convert.ToBase64String(randomBytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        var tokenHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null) {
            user = new User{Email = email, CreatedAt = DateTime.UtcNow, LoginNumber = 0};
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        } 
    
        user.LastLoginAt = DateTime.Now;
        user.LoginNumber += 1;
        user.LoginTokenHash = tokenHash;
        user.LoginTokenExpiresAt = DateTime.UtcNow.AddMinutes(22);

        var link = $"{locate.TrimEnd('/')}/verify#token={Uri.EscapeDataString(token)}";
        await emailSender.SendLoginLinkAsync(email, link);

        user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        return user;
    }
}