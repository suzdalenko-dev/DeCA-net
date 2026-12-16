using System.Security.Claims;
using decanet.Models;
using decanet.Repository;
namespace decanet.App;

public static class AppRoutes{
    public static void MapAppRoutes(WebApplication app)
    {
        // http://localhost:5006/api                           https://deca.runasp.net
        app.MapGet("/api", async (UserRepository repository) => {
            var users = await repository.GetUsersAsync();
            return Results.Ok(new { users });
        }).RequireAuthorization();

        // http://localhost:5006/api/login?email=suzdalenko.dev@gmail.com&locate=http://localhost:4200/verify     https://deca.runasp.net/api/login?email=suzdalenko.dev@gmail.com&locate=http://deca.runasp.net/verify
        app.MapPost("/api/login", async (UserRepository repository, LoginRequest request) => {
            var user = await repository.LoginWithEmailAsync(request.Email.Trim().ToLower(), request.Locate);
            return Results.Ok(new { user });
        });

        app.MapPost("/api/put_token_get_jwt", async (UserRepository repository, JWTRequest jwtrequest) => {
            var result = await repository.CreateJWT(jwtrequest.Email.Trim().ToLower(), jwtrequest.Token, jwtrequest.UserId);
            if(result == null) return Results.Unauthorized(); 
            return Results.Ok(new { user = result });
        });

        app.MapPost("/api/save_data_company", async (UserRepository repository, SaveCompanyRequest sc, ClaimsPrincipal cp) => { // 18.3
            var result = await repository.SaveDataCompany(sc, cp);
            if(result == null) return Results.Unauthorized(); 
            return Results.Ok(new { user = result });
        }).RequireAuthorization();

        app.MapGet("api/get_company_data", async (UserRepository repository, ClaimsPrincipal cp) => {
            var result = await repository.GetDataCompany(cp);
            return Results.Ok(new { user = result });
        }).RequireAuthorization();

        app.MapPost("api/save_truck_data", async (UserRepository repository, List<TruckRequest?> trucks, ClaimsPrincipal cp) => {
            var result = await repository.SaveTruckData(trucks, cp);
            return Results.Ok(new { user = result });
        });

        app.MapPost("api/delete_truck_line", async (UserRepository repository, ClaimsPrincipal cp, TruckRequest tr) => {
            var result = await repository.DeleteTruckLine(cp, tr.Id);
            return Results.Ok(new { user = result });
        });
    }
}