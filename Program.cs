using Microsoft.EntityFrameworkCore;
using decanet.App;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAppServices(builder.Configuration);

var app = builder.Build();

Console.WriteLine($"ENTORNO: {app.Environment.EnvironmentName}");

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>()?.Error;
        context.Response.StatusCode = 500;
        await context.Response.WriteAsync(exception?.ToString() ?? "Error desconocido");
    });
});

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowAll");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
AppRoutes.MapAppRoutes(app);

app.Run();