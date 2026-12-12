using Microsoft.EntityFrameworkCore;  // importamos Microsoft.EntityFrameworkCore, que contiene las clases y métodos de Entity Framework Core.
using decanet.App;

var builder = WebApplication.CreateBuilder(args); // Configuración de la aplicación, variables de entorno, configuracion de los servicios

// Registrar todos los servicios
builder.Services.AddAppServices(builder.Configuration);

var app = builder.Build();
// Capturar excepciones y mostrar el mensaje original
app.UseExceptionHandler(errorApp => {
    errorApp.Run(async context => {
        var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>() ?.Error;
        context.Response.StatusCode = 500;
        await context.Response.WriteAsync(exception?.ToString() ?? "Error desconocido");
    });
});

// 2. Publica el endpoint que devuelve el documento JSON
if (app.Environment.IsDevelopment()){
    app.MapOpenApi();
}

app.UseCors("AllowAll");    // Activar CORS
app.UseHttpsRedirection();  // Este middleware redirige las peticiones HTTP a HTTPS cuando ASP.NET Core conoce el puerto HTTPS correspondiente.
app.UseAuthentication();    // 1. Identificar y validar el usuario
app.UseAuthorization();     // 2. Comprobar si puede acceder
app.MapControllers();       // Esta instrucción publica los endpoints definidos en tus controladores.
AppRoutes.MapAppRoutes(app);
app.Run();
