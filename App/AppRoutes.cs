using System.Security.Claims;
using decanet.Models;
using decanet.Repository;
using decanet.Service;
namespace decanet.App;

public static class AppRoutes{
    public static void MapAppRoutes(WebApplication app){
        app.MapGet("/", async (UserRepository repository) => repository.Empty());

        // http://localhost:5006/api                           https://deca.runasp.net
        app.MapGet("/api", (UserRepository repository) => repository.GetUsersAsync());


        /* Entity User */
        app.MapPost("/api/login", async (UserRepository repository, LoginRequest request) => 
            await repository.LoginWithEmailAsync(request.Email.Trim().ToLower(), request.Locate));

        app.MapPost("/api/put_token_get_jwt", async (UserRepository repository, JWTRequest jwtrequest) => 
            await repository.CreateJWT(jwtrequest.Email.Trim().ToLower(), jwtrequest.Token, jwtrequest.UserId)
        );

        app.MapPost("/api/save_data_company", async (UserRepository repository, SaveCompanyRequest sc, ClaimsPrincipal cp) =>
            repository.SaveDataCompany(sc, cp)).RequireAuthorization();

        app.MapGet("api/get_company_data", async (UserRepository repository, ClaimsPrincipal cp) => {
            var result = await repository.GetDataCompany(cp);
            return Results.Ok(new { user = result });
        }).RequireAuthorization();



        /* Entity Truck */
        app.MapPost("api/save_truck_data", async (TruckRepository truckRepository, List<TruckRequest?> trucks, ClaimsPrincipal cp) => {
            var result = await truckRepository.SaveTruckData(trucks, cp);
            return Results.Ok(new { user = result });
        }).RequireAuthorization();

        app.MapPost("api/delete_truck_line", async (TruckRepository truckRepository, ClaimsPrincipal cp, TruckRequest tr) => {
            var result = await truckRepository.DeleteTruckLine(cp, tr.Id);
            return Results.Ok(new { user = result });
        }).RequireAuthorization();



        /* Enity DECA */
        app.MapPost("api/save_new_deca", async (DecaRepository decaRepository, ClaimsPrincipal cp, DecaRequest decaRequest) => {
            var result = await decaRepository.CreateNewDeca(cp, decaRequest);
            return Results.Ok(new { deca = result });
        }).RequireAuthorization();

        app.MapPost("api/get_deca_by_id", async (DecaRepository decaRepository, ClaimsPrincipal cp, DecaId decaId) => {
            var result = await decaRepository.GetDecaById(cp, decaId.Id);
            return Results.Ok(new { deca = result });
        }).RequireAuthorization();

        app.MapPost("api/delete_deca", async (DecaRepository decaRepository, ClaimsPrincipal cp) => {
            var result = await decaRepository.DeleteDeca(cp);
            return Results.Ok(new { deca = result });
        }).RequireAuthorization();


        /* DOWNLOAD FILE */
        app.MapGet("/api/download/{userId:int}/{year:int}/{fileName}", (int userId, int year, string fileName, DownloadFile df) => {
            return df.Download(userId, year, fileName);
        });
    }
}

/*
id
decaNum
decaUrl
truckId
userId
*/