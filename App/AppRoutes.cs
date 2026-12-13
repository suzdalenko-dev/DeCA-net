using decanet.Models;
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

        // http://localhost:5006/api/login?email=suzdalenko.dev@gmail.com&locate=http://localhost:4200/verify     https://deca.runasp.net/api/login?email=suzdalenko.dev@gmail.com&locate=http://deca.runasp.net/verify
        app.MapPost("/api/login", async (UserRepository repository, LoginRequest request) => {
            var user = await repository.LoginWithEmailAsync(request.Email, request.Locate);
            return Results.Ok(new { user });
        });

        app.MapPost("/api/put_token_get_jwt", async (UserRepository repository, JWTRequest jwtrequest) => {
            var result = await repository.CreateJWT(jwtrequest.Email, jwtrequest.Token, jwtrequest.User_id);
            if(result == null) return Results.Unauthorized(); 
            return Results.Ok(new { user = result });
        });
    }
}