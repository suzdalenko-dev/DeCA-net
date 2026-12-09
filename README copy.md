una API que consulta empleados en una base de datos:

public class EmployeeController : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        // Consultar la base de datos.
        // Buscar al empleado.
        // Devolver el resultado.
    }
}


EmployeeController (Recibe la petición HTTP) Llama al servicio 
    > EmployeeService (Contiene la lógica de negocio) Consulta los datos
    > EmployeeDbContext (Entity Framework Core) SQL
    > Base de datos

public interface IEmployeeService
{
    Task<Employee?> GetByIdAsync(int id);
}

    se podria trabajar por ejemplo:
        public class EmployeeService : IEmployeeService
        {
            // Consulta SQL Server mediante EF Core.
        }
        public class EmployeeServiceOracle : IEmployeeService
        {
            // Consulta Oracle.
        }

pero vamos a trabajar asi:
public class EmployeeService : IEmployeeService
{
    private readonly EmployeeDbContext _context;

    public EmployeeService(EmployeeDbContext context)
    {
        _context = context;
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
    }
}

ya que tenemos:
builder.Services.AddScoped<IEmployeeService, EmployeeService>();


Registro	    Comportamiento
AddTransient	Crea una instancia nueva cada vez que se solicita.
AddScoped	    Una instancia por petición HTTP.
AddSingleton	Una instancia compartida durante toda la vida de la aplicación.


[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeeController(IEmployeeService service)
    {
        _service = service;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _service.GetByIdAsync(id);

        if (employee == null)
            return NotFound();

        return Ok(employee);
    }
}


Diseñar, desplegar y mantener infraestructura y servicios en Microsoft Azure.

2. Qué vamos a aprender para Netkia
Este sería nuestro itinerario práctico:
1
Fundamentos y administración de Azure

- Suscripciones y grupos de recursos.
- Regiones y centros de datos.
- Microsoft Entra ID, usuarios, roles y permisos (RBAC).

2
Infraestructura

- Máquinas virtuales (Windows y Linux).
- Redes virtuales, IP, DNS, firewalls.
- Almacenamiento y copias de seguridad.

3
Servicios para aplicaciones .NET

- Azure App Service: publicar ASP.NET Core.
- Azure SQL Database: alojar bases de datos.
- Azure Storage: almacenar archivos.
- Azure Key Vault: proteger contraseñas y secretos.

4
Despliegue y mantenimiento

- Publicación desde Visual Studio y GitHub.
- Configuración de entornos.
- Azure Monitor y Application Insights.
- Logs, alertas, rendimiento y costes.

5
Automatización y arquitectura

- Docker y Azure Container Apps.
- Infraestructura como código con Bicep.
- CI/CD con GitHub Actions o Azure DevOps.



Mi propuesta es empezar con una aplicación ASP.NET Core y aprender las tres modalidades principales comparándolas.
1. Crear una máquina virtual Ubuntu y desplegar una API .NET mediante SSH.
2. Desplegar exactamente la misma API mediante Azure App Service.
3. Crear Azure SQL y conectar nuestra API mediante EF Core.
4. Convertir nuestra API en un contenedor Docker.
5. Desplegarla en Azure Container Apps.
6. Añadir mensajería, seguridad y monitorización.