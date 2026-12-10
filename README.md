1. Flujo de autorizacion en DECA  
1. Login en Angular  
   El usuario introduce su email y pulsa «Continuar».  
2. POST /api/user/login  
   El backend busca al usuario por email. Si no existe, lo crea. Genera un token aleatorio, guarda su hash y envía el enlace por correo.  
3. Correo electrónico  
   El usuario recibe un enlace hacia Angular, por ejemplo /verify#token=....  
4. Verificación en Angular  
   La página verify lee el token de la URL y lo envía al backend.  
5. POST /api/user/verify  
   El backend comprueba el hash, la caducidad y que no se haya utilizado. Si todo es correcto, invalida el token mágico y genera un JWT.  
6. Sesión autenticada   
   Angular conserva la sesión y puede navegar al dashboard. Las siguientes peticiones a la API se autentican mediante JWT.  



[https://deca.runasp.net](https://deca.runasp.net)


[http://localhost:5006/api/user/login?email=alexey@gmail.com&password=123456](http://localhost:5006/api/user/login?email=alexey@gmail.com&password=123456)


dotnet build > bin
    Lee el archivo DeCa.csproj.
    Comprueba las dependencias y restaura los paquetes NuGet si es necesario.
    Compila tus archivos .cs.
    Comprueba errores y advertencias.
    Genera los archivos compilados de tu aplicación.

dotnet publish -c Release > artifacts\bin\Release\net10.0\publish\*



1. C# y programación orientada a objetos
Base fundamental
- Clases, objetos, propiedades y métodos.
- Constructores y sobrecarga.
- Interfaces y clases abstractas.
- Herencia y polimorfismo. (heredar de clases abstactas, interfaces o otras clases, 
    polimorfismo: trabajamos con diferentes tipos de objetos a través de un contrato común.
)
- Encapsulación. (propiedades y methodos privados)
- SOLID.
- Generics.
- LINQ: Where, Select, First, Single, Any, GroupBy.
- Delegates, Events y Lambda expressions.
- Async/Await, Task y CancellationToken.
- Excepciones y gestión de errores.
Objetivo: escribir código C# limpio, reutilizable y mantenible.

2. ASP.NET Core
- Qué es .NET y qué es ASP.NET Core.
- MVC y Web API.
- Controllers y Actions.
- Routing y atributos HTTP.
- Model Binding.
- DTO (Data Transfer Objects).
- Validaciones con Data Annotations.
- Middleware.
- Dependency Injection.
- Configuration y appsettings.json.
- Logging.
- Swagger / OpenAPI.
Objetivo: desarrollar una API REST profesional.

3. Entity Framework Core
Especialmente importante
- ORM: qué es y para qué sirve.
- DbContext y DbSet.
- Entidades y relaciones.
- Code First y Database First.
- Fluent API y Data Annotations.
- Primary Keys y Foreign Keys.
- Relaciones 1:1, 1:N y N:N.
- Migrations.
- CRUD.
- LINQ to Entities.
- Eager Loading (Include).
- Explicit Loading y Lazy Loading.
- Tracking y AsNoTracking.
- SaveChanges y SaveChangesAsync.
- Transacciones.
- Concurrencia optimista.
- Consultas SQL y rendimiento.
Objetivo: gestionar bases de datos profesionales desde C#.

4. Arquitectura de aplicaciones
- Arquitectura por capas.
- Controllers, Services y Repositories.
- Separación de responsabilidades.
- Dependency Injection.
- Repository Pattern.
- Unit of Work.
- Clean Architecture.
- Domain Driven Design (DDD).   Domain Driven Design (DDD)
- SOLID aplicado a proyectos reales.
Objetivo: organizar aplicaciones grandes sin concentrar toda la lógica en los Controllers.

5. Seguridad y autenticación
- Authentication y Authorization.
- ASP.NET Core Identity.
- JWT (JSON Web Tokens).
- Roles y Claims.
- Policies.
- Password Hashing.
- CORS.
- Protección de endpoints.
- Gestión de secretos.
Objetivo: desarrollar APIs con usuarios, permisos y seguridad.

6. Testing y calidad del código
- Unit Testing.
- xUnit.
- NUnit.
- Moq.
- Integration Testing.
- WebApplicationFactory.
- Testing de Controllers y Services.
- Testing de Entity Framework.
- TDD.
- SOLID y Clean Code.
Objetivo: comprobar automáticamente que la aplicación funciona.

7. Arquitecturas avanzadas y microservicios
- REST API.
- Microservicios.
- Comunicación síncrona y asíncrona.
- RabbitMQ.
- Azure Service Bus.
- API Gateway.
- Event-driven Architecture.
- CQRS.
- Mediator Pattern.
- Resiliencia y tolerancia a fallos.
Objetivo: entender cómo se construyen sistemas distribuidos.

8. Bases de datos y rendimiento
- SQL Server.
- Oracle.
- PostgreSQL.
- Índices.
- Joins.
- Stored Procedures.
- Vistas.
- Transacciones.
- Optimización de consultas.
- N+1 Problem.
- Connection Pooling.
- Query Execution Plans.
Objetivo: no depender exclusivamente de Entity Framework para resolver problemas de base de datos.

9. Docker y despliegue
- Docker.
- Dockerfile.
- Docker Compose.
- Contenedores.
- Variables de entorno.
- Configuración por entornos.
- Publicación de aplicaciones .NET.
- IIS y Kestrel.
- CI/CD.
- GitHub Actions.
Objetivo: llevar una aplicación desde tu ordenador hasta producción.

10. Azure y entorno profesional
- Azure App Service.
- Azure SQL.
- Azure Storage.
- Azure Key Vault.
- Azure Functions.
- Azure Service Bus.
- Azure DevOps.
- Monitorización y Application Insights.