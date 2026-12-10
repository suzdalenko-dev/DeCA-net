using decanet.Models;
using decanet.Data;
using Microsoft.EntityFrameworkCore;
using decanet.Service;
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

    public async Task<object?> LoginWithEmailAsync(string email) {
        EmailSender emailSender = new EmailSender(new ConfigurationBuilder().AddUserSecrets<Program>().Build());
        string link = $"https://deca.runasp.net/login?email={email}";
        
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user != null) {
            user.LastLoginAt = DateTime.Now;
            user.LoginNumber += 1;
            await _context.SaveChangesAsync();
            await emailSender.SendLoginLinkAsync(email, link);
            return user;
        }
        user = new User {Email = email, CreatedAt = DateTime.Now, LastLoginAt = DateTime.Now, LoginNumber = 1};
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        await emailSender.SendLoginLinkAsync(email, link);

        user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        return user;
    }
}