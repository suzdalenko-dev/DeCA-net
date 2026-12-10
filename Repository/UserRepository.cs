using decanet.Models;
using decanet.Data;
using Microsoft.EntityFrameworkCore;


namespace decanet.Repository;
public class UserRepository
{
    private readonly DeCaDbContext _context;
    public UserRepository(DeCaDbContext context)
    {
        _context = context;
    }
    public async Task<object> GetUsersAsync() {
        var users = await _context.Users
            .AsNoTracking()
            .Select(u => new
            {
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
}