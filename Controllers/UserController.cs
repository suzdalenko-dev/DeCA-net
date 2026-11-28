using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using decanet.Data;
using decanet.Service;
using decanet.Models;
using decanet.DataClass;

namespace decanet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly DeCaDbContext _context;
    private readonly EmailSender _emailSender;
    private readonly IConfiguration _configuration;
    public UserController(DeCaDbContext context, EmailSender emailSender, IConfiguration configuration)
    {
        _context       = context;
        _emailSender   = emailSender;
        _configuration = configuration;
    }

    // https://deca.runasp.net/
    // http://localhost:5006/
    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        var users = await _context.Users
            .AsNoTracking()
            .Select(u => new { u.Id, u.Email, u.CreatedAt, u.LastLoginAt, u.LoginNumber })
            .Where(u => u.Id > 0)
            .OrderBy(u => u.Id)
            .ToListAsync();

        bool connected = await _context.Database.CanConnectAsync();

        var example = new List<object?> {
            new { x = 1, y = 2, list = new[]{"string"} },
            new { x = 1, y = 2, list = new[]{new { name = "Alexey", age = new { name = "Alexey", age = new { name = "Alexey", age = new { name = "Alexey", age = 43 } } } }} }
        };

        example.Add(new { x = 1, y = 2, list = new List<object?>() });
        example.Add(null);
        example.Add("123");
        example.Add(new { name = "Alexey", age = 43 });

        return Ok(new
        {
            date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") .Substring(0, 10) ,
            info = "Alexey Suzdalenko",
            users = users,
            connected = connected,
            example = example
        });

    }

    // http://localhost:5006/api/user/login?email=alexey@gmail.com
    [HttpGet("login")]
    public IActionResult Loginget(string email)
    {

        return Ok(new
        {
            date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            info = "Login successful",
            x = email
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] string email)
    {
        email = email.Trim().ToLowerInvariant();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        byte[] bytes = RandomNumberGenerator.GetBytes(32);

        if (user == null){
            user = new User {
                Email = email,
                CreatedAt = DateTime.Now,
                LastLoginAt = DateTime.Now,
                LoginNumber = 1
            };
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        if (user != null) {
            string token = Convert.ToBase64String(bytes).Replace("+", "-").Replace("/", "_").Replace("=", "");
            string link = $"http://127.0.0.1:3001/verify#token={token}";
            //  string link = $"https://documento-deca-net.web.app/verify#token={token}";

            byte[] tokenBytes = System.Text.Encoding.UTF8.GetBytes(token);
            byte[] hashBytes = SHA256.HashData(tokenBytes);
            string tokenHash = Convert.ToBase64String(hashBytes);

            user.LoginTokenHash = tokenHash;
            user.LastLoginAt = DateTime.Now;
            user.LoginNumber = user.LoginNumber + 1;
            user.LoginTokenExpiresAt = DateTime.Now.AddDays(11);
            await _context.SaveChangesAsync();
            await _emailSender.SendLoginLinkAsync(email, link);

            return Ok(new { message = "Correo Enviado", id = user.Id, email = user.Email });
        }
        else {
            return Ok(new { message = "ERROR", id = 0, email = email });
        }
    }


    [HttpPost("verify")]
    public async Task<IActionResult> Verify([FromBody] VerifyRequest request)
    {
        Console.WriteLine("==========================================================================");

        if (string.IsNullOrWhiteSpace(request.Token)) return BadRequest(new { message = "Token no proporcionado" });

        // string token  => bytes array
        byte[] tokenBytes = System.Text.Encoding.UTF8.GetBytes(request.Token);
        Console.WriteLine("request.Token"+request.Token );
        // bytes array  => has bytes array 32 bytes
        byte[] hashBytes = SHA256.HashData(tokenBytes);

        Console.WriteLine("hashBytes="+hashBytes.ToString());
        Console.WriteLine("");

        // bytes hash array =>
        string tokenHash = Convert.ToBase64String(hashBytes);

        var user = await _context.Users.FirstOrDefaultAsync(u => u.LoginTokenHash == tokenHash);

        if (user == null) return Unauthorized(new { message = "Token inválido" });
        if (user.LoginTokenExpiresAt == null || user.LoginTokenExpiresAt <= DateTime.Now) { return Unauthorized(new { message = "El enlace ha caducado" });}

        string? jwtKey = _configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(jwtKey)) throw new InvalidOperationException("No está configurada la clave JWT");

        // 1. Obtener la clave secreta
        byte[] keyBytes = Convert.FromBase64String(jwtKey);

        // 2. Crear la clave de seguridad
        var securityKey = new SymmetricSecurityKey(keyBytes);

        // 3. Definir el algoritmo de firma
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        // 4. Crear los datos del usuario (claims)
        var claims = new[] {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email)
        };

        // 5. Crear el JWT
        var jwt = new JwtSecurityToken(
            issuer: "DeCA",
            audience: "DeCA",
            claims: claims,
            notBefore: DateTime.Now,
            expires: DateTime.Now.AddDays(22),
            signingCredentials: credentials
        );

        Console.WriteLine("==========================================================================");
        Console.WriteLine("request.Token="+request.Token );

        // 6. Convertir el JWT a texto
        string token = new JwtSecurityTokenHandler().WriteToken(jwt);
        
        user.LoginTokenHash      = null;
        user.LoginTokenExpiresAt = null;
        user.LastLoginAt         = DateTime.Now;
        user.LoginNumber         = user.LoginNumber + 1;
        await _context.SaveChangesAsync();

        return Ok(new {message = "Autenticación correcta", id = user.Id, email = user.Email, accessToken = token});

    }
}

/*
Task            representa una operación que puede terminar en el futuro.
IActionResult   es una interfaz de ASP.NET Core que representa el resultado de una acción HTTP.
LoginRequest    es una clase que representa los datos que recibes del cliente
dotnet user-secrets set "Jwt:Key" "****"
*/