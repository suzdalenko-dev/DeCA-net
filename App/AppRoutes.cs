using System.Security.Claims;
using decanet.Models;
using decanet.Repository;
namespace decanet.App;

public static class AppRoutes{
    public static void MapAppRoutes(WebApplication app)
    {
        // http://localhost:5006                            https://deca.runasp.net
        app.MapGet("/api", async (UserRepository repository) => {
            var users = await repository.GetUsersAsync();
            return Results.Ok(new { users });
        }).RequireAuthorization();

        // http://localhost:5006/api/login?email=suzdalenko.dev@gmail.com&locate=http://localhost:4200/verify     https://deca.runasp.net/api/login?email=suzdalenko.dev@gmail.com&locate=http://deca.runasp.net/verify
        app.MapPost("/api/login", async (UserRepository repository, LoginRequest request) => {
            var user = await repository.LoginWithEmailAsync(request.Email, request.Locate);
            return Results.Ok(new { user });
        });

        app.MapPost("/api/put_token_get_jwt", async (UserRepository repository, JWTRequest jwtrequest) => {
            var result = await repository.CreateJWT(jwtrequest.Email, jwtrequest.Token, jwtrequest.UserId);
            if(result == null) return Results.Unauthorized(); 
            return Results.Ok(new { user = result });
        });
        // UserRepository repository, SaveCompanyRequest screquest, ClaimsPrincipal currentUser
        app.MapGet("/api/save_data_company", async (UserRepository repository, ClaimsPrincipal currentUser) => {
            var userId = currentUser.FindFirstValue(ClaimTypes.NameIdentifier);
            var email  = currentUser.FindFirstValue(ClaimTypes.Email);

            Console.WriteLine(userId);
            Console.WriteLine(email);
            
            return Results.Ok(new { user = "result" });

            // var result = await repository.SaveDataCompany(screquest);
            // if(result == null) return Results.Unauthorized(); 
            // return Results.Ok(new { user = result });
        });
    }
}