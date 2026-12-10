using decanet.Repository;
namespace decanet.App;

public static class AppRoutes{
    public static void MapAppRoutes(WebApplication app)
    {
        // http://localhost:5006                            https://deca.runasp.net
        app.MapGet("/", async (UserRepository repository) => {
            var users = await repository.GetUsersAsync();
            return Results.Ok(new { users });
        });

        // http://localhost:5006/api/login?email=suzdalenko.dev@gmail.com                        https://deca.runasp.net/api/login?email=1&locate=1
        app.MapGet("/api/login", async (UserRepository repository, string email, string locate) => {
            var user = await repository.LoginWithEmailAsync(email, locate);
            return Results.Ok(new { user });
        });
    }
}