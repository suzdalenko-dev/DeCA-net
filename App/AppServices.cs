
using Microsoft.EntityFrameworkCore;
using decanet.Data;
using decanet.Repository;
using decanet.Service;

namespace decanet.App;

public static class AppServices
{
    public static IServiceCollection AddAppServices(this IServiceCollection services, IConfiguration configuration) {
        // Controladores y OpenAPI
        services.AddControllers();
        services.AddOpenApi();

        // Base de datos
        services.AddDbContext<DeCaDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DeCa")));

        // Repositorios
        services.AddScoped<UserRepository>();
        // Servicios
        services.AddTransient<EmailSender>();
        // CORS
        services.AddCors(options => {
            options.AddPolicy("AllowAll", policy => { policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader(); });
        });

        return services;
    }
}
