using decanet.Models;
using decanet.Data;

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
            .Where(u => u.Id > 0)
            .OrderByDescending(u => u.Id)
            .ToListAsync();
    }
}