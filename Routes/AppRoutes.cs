
using Microsoft.EntityFrameworkCore;
using decanet.Data;
using decanet.Repository;
namespace decanet.Routes;

public static class AppRoutes{
    public static void MapAppRoutes(WebApplication app)
    {
        // http://localhost:5006                            https://deca.runasp.net
        app.MapGet("/", async (UserRepository repository) => {
            var users = await repository.GetUsersAsync();
            return Results.Ok(new { users });
        });
    }
}