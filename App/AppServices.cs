
using Microsoft.EntityFrameworkCore;
using decanet.Repository;
using decanet.Service;
using decanet.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace decanet.App;

public static class AppServices
{
    public static IServiceCollection AddAppServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Controladores y OpenAPI
        services.AddControllers();
        services.AddOpenApi();

        // Base de datos
        services.AddDbContext<DeCaDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DeCa")));

        // Repositorios
        services.AddScoped<UserRepository>();
        services.AddScoped<TruckRepository>();
        services.AddScoped<DecaRepository>();

        // Servicios
        services.AddTransient<EmailSender>();
        services.AddTransient<DecaService>();
        services.AddTransient<DownloadFile>();
        
        // CORS
        services.AddCors(options => { options.AddPolicy("AllowAll", policy => { policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader(); }); });

        // Autenticación JWT
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => {
            options.TokenValidationParameters = new TokenValidationParameters{
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"] ?? throw new InvalidOperationException("Falta Jwt:Key"))),
                ClockSkew = TimeSpan.Zero
            };
        });

        services.AddAuthorization();

        return services;
    }
}
