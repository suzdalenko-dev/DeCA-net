using decanet.Models;
using decanet.Data;
using decanet.Models;
using Microsoft.EntityFrameworkCore;


namespace decanet.Repository;
public class UserRepository
{
    private readonly DeCaDbContext _context;
    public UserRepository(DeCaDbContext context)
    {
        _context = context;
    }
    public async Task<List<User>> GetUsersAsync(){
        return await _context.Users
            .AsNoTracking()
            .Select(u => new { Id = u.Id, Name = u.Name, Email = u.Email, CreatedAt = u.CreatedAt })
            .Where(u => u.Id > 0)
            .OrderByDescending(u => u.Id)
            .ToListAsync();
    }
}