
using Microsoft.EntityFrameworkCore;
using decanet.Data;
namespace decanet.Routes;

public static class AppRoutes
{
    public static void MapAppRoutes(this WebApplication app)
    {
        // https://deca.runasp.net                     http://localhost:5006
        app.MapGet("/", async (DeCaDbContext context) => {
            var users = await context.Users
                .AsNoTracking()
                .Select(u => new { u.Id, u.Email, u.CreatedAt, u.LastLoginAt, u.LoginNumber })
                .Where(u => u.Id > 0)
                .OrderBy(u => u.Id)
                .ToListAsync();

            bool connected = await context.Database.CanConnectAsync();

            return Results.Ok(new {
                date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") .Substring(0, 10) ,
                info = "Alexey Suzdalenko",
                users = users,
                connected = connected
            });
        });
    }
}