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

         // http://localhost:5006                            https://deca.runasp.net
        app.MapGet("/api/login", async (UserRepository repository, string email) => {
            var user = await repository.LoginWithEmailAsync(email);
            return Results.Ok(new { user });
        });
    }
}