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

        // http://localhost:5006/api/login?email=suzdalenko.dev@gmail.com&user_id=1&locate=http://localhost:4200/verify     https://deca.runasp.net/api/login?email=suzdalenko.dev@gmail.com&user_id=1&locate=http://deca.runasp.net/verify
        app.MapGet("/api/login", async (UserRepository repository, string email, string locate, string user_id) => {
            var user = await repository.LoginWithEmailAsync(email, locate, user_id);
            return Results.Ok(new { user });
        });

        app.MapGet("/api/put_token_get_jwt", async (UserRepository repository, string token, string email) => {
            var result = await repository.CreateJWT(email, token);
            if(result == null) return Results.Unauthorized(); 
            return Results.Ok(new { user = result });
        });
    }
}