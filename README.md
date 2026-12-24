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


-------------------------------------------------------------------------   


Es la base del puesto. Deberías poder explicar cómo funciona una aplicación ASP.NET Core y no limitarte a escribir código.

Preguntas que debes saber responder:
1. ¿Qué diferencias hay entre .NET Framework y .NET moderno?
    el ultimo es mas moderno y mas avanzado, multiplataforma y de código abierto. El primero es más antiguo, solo funciona en Windows y no es de código abierto.
2. ¿Qué es ASP.NET Core?
    Framwork de Microsoft para crear aplicaciones web modernas, multiplataforma y de alto rendimiento.
3. ¿Qué diferencia hay entre una API REST y una aplicación MVC?
    Uno nos devuelve json/xml o el otro plantillas html con datos.
4. ¿Qué es el middleware en ASP.NET Core?
    Es codigo que se puede ejecutar antes o despues de una peticion http. Se encarga de procesar la peticion y la respuesta. Se configura en Program.cs y se ejecuta en orden.
5. ¿Qué función tiene Program.cs?
    Es el punto de entrada de la aplicacion. Configura servicios, middlewares y endpoints.
6. ¿Qué es la inyección de dependencias (DI)?
    Controller → Service → Repository → DbContext → Base de datos
7. ¿Qué diferencias existen entre Transient, Scoped y Singleton?
    Transient, Scoped y Singleton son tres formas de registrar servicios en el contenedor de inyección de dependencias (DI).
    Transient: una instancia nueva cada vez que se solicita el servicio.
    Scoped: una instancia por cada solicitud HTTP.
    Singleton: una instancia compartida por toda la aplicación.
8. ¿Qué es IServiceCollection?
    IServiceCollection: donde registras qué servicios existen y cómo deben durar.
    builder.Services: es la colección de servicios (IServiceCollection)
    Concepto	        Qué es
    IServiceCollection	Interfaz que representa la colección de registros.
    builder.Services	Objeto que contiene esos registros en memoria RAM.
9. ¿Qué diferencia hay entre IEnumerable, ICollection e IQueryable?
    IEnumerable: recorrer elementos en memoria (no se puede añadir, eliminar)
    ICollection: trabajar con una colección que permite añadir, eliminar y contar elementos.
        (Se utiliza habitualmente en las relaciones de Entity Framework Core para representar colecciones de entidades relacionadas)
    IQueryable: permite construir consultas que se ejecutan en la base de datos. (no es resultado final, es una consulta que se ejecuta en la base de datos)
10. ¿Qué diferencia hay entre async y await?
    async: indica que un método puede utilizar await y trabajar de forma asíncrona
    await: espera a que termine una operación asíncrona sin bloquear el hilo mientras espera.
    IActionResult
        return Ok(clientes);              // HTTP 200
        return NotFound();                // HTTP 404
        return BadRequest();              // HTTP 400
        return Unauthorized();            // HTTP 401
        return StatusCode(500);           // HTTP 500
11. ¿Qué es Task y cuándo utilizarías Task<T>?
    Task: representa una operación asíncrona que no devuelve un valor.
    Task<T>: representa una operación asíncrona que devuelve un valor de tipo T.
    Se utiliza Task cuando no necesitamos devolver un resultado, y Task<T> cuando necesitamos devolver un resultado de tipo T.
12. ¿Qué diferencia hay entre una clase abstracta y una interfaz?
    Clase abstracta: puede tener implementación de métodos y propiedades, 
        pero no se puede instanciar directamente. 
        Se utiliza para definir una base común para otras clases.
    Interfaz: solo define la firma de métodos y propiedades, 
        sin implementación. 
        Se utiliza para definir un contrato que las clases deben cumplir.
    Una clase puede implementar múltiples interfaces, pero solo puede heredar de una clase abstracta.
13. ¿Qué son los genéricos en C#?
    Los genéricos permiten definir clases, interfaces y métodos con un tipo de dato que se especifica en tiempo de compilación. 
    Esto permite crear código reutilizable y seguro para tipos, evitando conversiones innecesarias y errores en tiempo de ejecución.
14. ¿Qué diferencia hay entre record y class?
    class: es una estructura tradicional que puede tener estado y comportamiento.
    record: es una estructura que se utiliza principalmente para representar datos. 
        Los records generan automáticamente métodos como Equals, GetHashCode y ToString basados en sus propiedades.
15. ¿Cómo gestionarías excepciones en una API?
    try-catch o un middleware de manejo de excepciones global.

2. Entity Framework Core y bases de datos

1. ¿Qué es Entity Framework Core?
    ORM (Object-Relational Mapper) de Microsoft para .NET
    EF Core traduce operaciones de C# a SQL y convierte los resultados de SQL en objetos C#.
2. ¿Qué diferencia hay entre ORM y SQL?
    SQL es un lenguaje de consulta para bases de datos relacionales
    ORM es una herramienta que permite trabajar con bases de datos relacionales utilizando objetos y clases en un lenguaje de programación, como C#.
    // SELECT
    var users = await _context.Users.Where(u => u.Age > 30).ToListAsync();
    // INSERT
    _context.Users.Add(new User { Name = "Alexey", Age = 43 });
    // UPDATE
    var user = await _context.Users.FindAsync(1);
    user.Age = 44;
    // DELETE
    _context.Users.Remove(user);
    // Persistir cambios
    await _context.SaveChangesAsync();
3. ¿Qué es DbContext?
    DbContext es la clase principal de Entity Framework Core que representa una sesión de trabajo con la base de datos.
4. ¿Qué es DbSet<T>?
    Es una propiedad de DBContext que representa una colección de entidades de un tipo específico que se pueden consultar y guardar en la base de datos.
    DbSet<T> representa una colección de entidades de un tipo específico que se pueden consultar y guardar en la base de datos.
5. ¿Qué diferencia hay entre Add, Update, Remove y FindAsync?
    Add agrega una nueva entidad al contexto.
    Update marca una entidad existente como modificada.
    Remove marca una entidad existente para ser eliminada.
    FindAsync busca una entidad por su clave primaria de forma asíncrona.
6. ¿Qué hace SaveChangesAsync()?
    SaveChangesAsync guarda todos los cambios pendientes en el contexto en la base de datos de forma asíncrona.
7. ¿Qué son las migraciones?
    Las migraciones son archivos que contienen las diferencias entre el modelo de datos actual y el modelo de datos deseado, y se utilizan para actualizar la base de datos.
8. ¿Qué diferencia hay entre relaciones uno-a-uno, uno-a-muchos y muchos-a-muchos?
    Una relación uno-a-uno significa que una entidad está relacionada con exactamente una entidad del otro tipo.
    Una relación uno-a-muchos significa que una entidad está relacionada con cero o más entidades del otro tipo.
    Una relación muchos-a-muchos significa que varias entidades del primer tipo están relacionadas con varias entidades del segundo tipo.
9. ¿Qué diferencia hay entre Include y ThenInclude?
    Include se utiliza para cargar entidades relacionadas de primer nivel.
    ThenInclude se utiliza para cargar entidades relacionadas de niveles más profundos.
10. ¿Qué diferencia hay entre IQueryable e IEnumerable cuando trabajamos con EF Core?
    IQueryable permite construir consultas que se ejecutan en la base de datos, mientras que IEnumerable trabaja con colecciones en memoria. 
    IQueryable es más eficiente para consultas complejas, ya que se traduce a SQL y se ejecuta en la base de datos.
11. ¿Qué es el seguimiento de entidades (tracking)?
    El seguimiento de entidades (tracking) es el proceso mediante el cual Entity Framework Core mantiene un registro de los cambios realizados en las entidades cargadas desde la base de datos. 
    Esto permite que EF Core detecte qué entidades han sido modificadas, agregadas o eliminadas, y genere las instrucciones SQL correspondientes al llamar a SaveChanges() o SaveChangesAsync().
12. ¿Para qué sirve AsNoTracking()?
    AsNoTracking() se utiliza para deshabilitar el seguimiento de entidades en una consulta, lo que mejora el rendimiento cuando solo necesitamos leer datos sin realizar cambios. 
    Esto es útil en escenarios de solo lectura, ya que evita la sobrecarga de seguimiento de cambios y reduce el consumo de memoria.
13. ¿Qué es una transacción?
    Una transacción es un conjunto de operaciones que se ejecutan como una unidad atómica. 
    Esto significa que todas las operaciones dentro de la transacción deben completarse con éxito; si alguna falla, todas las operaciones se revierten para mantener la integridad de los datos.
14. ¿Qué es un índice SQL y para qué sirve?
    Un índice SQL es una estructura de datos que mejora la velocidad de las operaciones de consulta en una base de datos. 
    Los índices permiten a la base de datos localizar y acceder rápidamente a los registros sin tener que escanear toda la tabla, lo que mejora el rendimiento de las consultas.
15. ¿Cómo investigarías una consulta SQL lenta?
    Podrías utilizar las herramientas de diagnóstico de la base de datos para analizar el plan de ejecución y identificar cuellos de botella.
16. ¿Qué problemas puede provocar cargar demasiadas relaciones con Include?
    Cargar demasiadas relaciones puede provocar consultas complejas y lentas, además de aumentar el consumo de memoria y ancho de banda.
Pregunta práctica que podrían plantearte:

«Tenemos un sistema con millones de pedidos. Una consulta tarda varios segundos. ¿Cómo investigarías y optimizarías el problema?»

Deberías hablar de SQL generado, índices, filtros, paginación, proyecciones con Select, ejecución de consultas y análisis del rendimiento.

3. Azure y servicios cloud
Este es uno de los bloques más importantes porque la oferta exige experiencia desarrollando aplicaciones en Azure.
1. ¿Qué es Microsoft Azure?
2. ¿Qué diferencia hay entre IaaS, PaaS y SaaS?
3. ¿Qué diferencia hay entre una máquina virtual y Azure App Service?
4. ¿Qué es un App Service Plan?
5. ¿Qué es Azure SQL Database?
6. ¿Qué diferencia hay entre un servidor SQL lógico y una base de datos SQL?
7. ¿Cómo desplegarías una API ASP.NET Core en Azure?
8. ¿Cómo conectarías App Service con Azure SQL?
9. ¿Cómo gestionarías las cadenas de conexión y los secretos?
10. ¿Qué es una identidad administrada (Managed Identity)?
11. ¿Cómo concederías permisos a una aplicación para acceder a Azure SQL?
12. ¿Qué es Azure Key Vault?
13. ¿Qué es Azure Monitor?
14. ¿Qué es Application Insights?
15. ¿Cómo configurarías un entorno de desarrollo y otro de producción?
16. ¿Qué son las variables de entorno?
17. ¿Cómo investigarías un error HTTP 500 en una aplicación desplegada en Azure?
Pregunta de arquitectura:
«Tenemos una API ASP.NET Core y una base de datos SQL Server. ¿Cómo desplegarías ambas en Azure y cómo protegerías la comunicación entre ellas?»
Aquí debemos saber explicar App Service, Azure SQL, Managed Identity, permisos, configuración, logs y monitorización.

4. Arquitectura distribuida y microservicios

Este es probablemente el bloque en el que más tenemos que avanzar.
1. ¿Qué es una arquitectura monolítica?
2. ¿Qué es una arquitectura distribuida?
3. ¿Qué es un microservicio?
4. ¿Qué diferencias existen entre una aplicación monolítica y una arquitectura de microservicios?
5. ¿Cómo dividirías una aplicación grande en varios servicios?
6. ¿Cada microservicio debería tener su propia base de datos?
7. ¿Cómo se comunican dos aplicaciones ASP.NET Core?
8. ¿Qué es una API REST?
9. ¿Qué diferencia hay entre comunicación síncrona y asíncrona?
10. ¿Qué es un API Gateway?
11. ¿Qué es el descubrimiento de servicios (Service Discovery)?
12. ¿Qué ocurre si un servicio deja de funcionar?
13. ¿Cómo evitarías que un fallo en un servicio afectase a todos los demás?
14. ¿Qué es la consistencia eventual?
15. ¿Qué es un patrón Saga?
Ejercicio práctico:
«Tenemos una aplicación de gestión de pedidos. Queremos separar usuarios, pedidos y notificaciones en servicios independientes. ¿Cómo diseñarías la arquitectura?»
Aquí utilizaremos nuestro proyecto para aprender a separar Orders API y AuthApi, y posteriormente incorporar otros servicios.

5. Escalabilidad y resiliencia

No basta con que una aplicación funcione. Debemos saber qué ocurre cuando tiene muchos usuarios, recibe muchas peticiones o falla alguna dependencia.
1. ¿Qué significa que una aplicación sea escalable?
2. ¿Qué diferencia hay entre escalabilidad vertical y horizontal?
3. ¿Qué es un balanceador de carga?
4. ¿Qué es una réplica de una aplicación?
5. ¿Qué significa que una aplicación sea stateless?
6. ¿Qué es el almacenamiento distribuido de sesiones?
7. ¿Qué es un cuello de botella?
8. ¿Qué es la tolerancia a fallos?
9. ¿Qué es un Circuit Breaker?
10. ¿Qué es un Retry Policy?
11. ¿Qué es un Timeout?
12. ¿Qué es un Health Check?
13. ¿Qué es un mecanismo de rate limiting?
14. ¿Cómo evitarías que una caída de la base de datos provocase un fallo generalizado?
Pregunta práctica:

«Nuestra API recibe 10.000 peticiones simultáneas. ¿Qué medidas tomarías para mantener el servicio disponible?»

Deberías hablar de escalado horizontal, balanceo, optimización de consultas, caché, asincronía, límites de peticiones y resiliencia.
6. SOLID, Clean Code y patrones de diseño
Imprescindible
Es importante que no te limites a memorizar las cinco letras de SOLID. Debes poder reconocer problemas en código y solucionarlos.
1. ¿Qué significa cada principio SOLID?
2. ¿Qué es el principio de responsabilidad única?
3. ¿Qué es la inversión de dependencias?
4. ¿Qué diferencia hay entre acoplamiento y cohesión?
5. ¿Por qué no deberíamos colocar toda la lógica de negocio en un controlador?
6. ¿Qué es Clean Code?
7. ¿Qué es el patrón Repository?
8. ¿Qué es el patrón Factory?
9. ¿Qué es el patrón Strategy?
10. ¿Qué es el patrón Singleton?
11. ¿Qué es el patrón Decorator?
12. ¿Qué es el patrón Dependency Injection?
13. ¿Qué diferencia hay entre un patrón de diseño y una arquitectura?
14. ¿Cuándo evitarías introducir una interfaz?
Ejercicio práctico: coger nuestro CreatingController y separar la lógica de creación de pedidos en una clase de servicio, justificando por qué lo hacemos.
7. Mensajería: RabbitMQ y Azure Service Bus
Muy valorable
Este bloque aparece expresamente en la oferta, por lo que merece la pena estudiarlo.
1. ¿Qué es un sistema de mensajería?
2. ¿Qué es un Message Broker?
3. ¿Qué es un Producer?
4. ¿Qué es un Consumer?
5. ¿Qué es una Queue?
6. ¿Qué es un Exchange en RabbitMQ?
7. ¿Qué diferencia hay entre comunicación HTTP y mensajería?
8. ¿Qué significa Event-Driven Architecture?
9. ¿Qué es un evento de dominio?
10. ¿Qué es un mensaje persistente?
11. ¿Qué ocurre si un Consumer está apagado?
12. ¿Qué es un ACK?
13. ¿Qué es un mensaje duplicado?
14. ¿Qué es la idempotencia?
15. ¿Qué diferencia hay entre RabbitMQ y Azure Service Bus?
16. ¿Qué es Dead Letter Queue?
Ejercicio práctico:

Cuando Orders API cree un pedido, publicará un evento OrderCreated. Un segundo servicio lo recibirá y procesará una notificación.
8. Docker y Kubernetes
Muy valorable
No es el núcleo imprescindible de la oferta, pero sí aparece como conocimiento valorable.
1. ¿Qué es Docker?
2. ¿Qué es una imagen Docker?
3. ¿Qué es un contenedor?
4. ¿Qué diferencia hay entre imagen y contenedor?
5. ¿Qué es un Dockerfile?
6. ¿Qué es Docker Compose?
7. ¿Qué es Kubernetes?
8. ¿Qué es un Pod?
9. ¿Qué es un Deployment?
10. ¿Qué es un Service en Kubernetes?
11. ¿Qué es un ConfigMap?
12. ¿Qué es un Secret?
13. ¿Qué diferencia hay entre Docker y Kubernetes?
14. ¿Qué es AKS?
15. ¿Cómo escalarías una aplicación desplegada en Kubernetes?
9. DDD y Arquitectura Hexagonal
Muy valorable
Son conceptos de arquitectura que pueden utilizar para evaluar tu capacidad de diseñar aplicaciones grandes.
1. ¿Qué es Domain-Driven Design?
2. ¿Qué es un dominio?
3. ¿Qué es una entidad?
4. ¿Qué es un Value Object?
5. ¿Qué es un Aggregate?
6. ¿Qué es un Aggregate Root?
7. ¿Qué es un Bounded Context?
8. ¿Qué es Arquitectura Hexagonal?
9. ¿Qué son los puertos y adaptadores?
10. ¿Qué diferencia hay entre la capa de dominio y la infraestructura?
11. ¿Por qué el dominio no debería depender de Entity Framework?
12. ¿Qué ventajas ofrece separar el dominio de la infraestructura?
10. Testing, Git y metodología ágil
Imprescindible / valorable
Testing:
1. ¿Qué es una prueba unitaria?
2. ¿Qué es una prueba de integración?
3. ¿Qué diferencia hay entre ambas?
4. ¿Qué es xUnit?
5. ¿Qué es Moq?
6. ¿Qué es un Mock?
7. ¿Qué es el patrón Arrange, Act, Assert?
8. ¿Qué es la cobertura de código?
9. ¿Qué es una prueba funcional?
Git:
1. ¿Qué diferencia hay entre Git y GitHub?
2. ¿Qué diferencia hay entre commit, push y pull?
3. ¿Qué es una rama (branch)?
4. ¿Qué es un Pull Request?
5. ¿Qué es un Merge Conflict?
6. ¿Qué estrategia de ramas utilizarías en un equipo?
7. ¿Qué es CI/CD?
8. ¿Qué función tiene GitHub Actions?
Metodología ágil:
1. ¿Qué es Scrum?
2. ¿Qué es un Sprint?
3. ¿Qué es una User Story?
4. ¿Qué es una Daily?
5. ¿Qué es una retrospectiva?
6. ¿Qué diferencia hay entre Scrum y Kanban?

11. Las 15 preguntas que yo priorizaría para N
Si tuviera que seleccionar las preguntas más importantes para preparar primero, serían estas:  
Nº	Pregunta  
1	¿Cómo funciona una aplicación ASP.NET Core?  
2	¿Qué es la inyección de dependencias y sus tres ciclos de vida?  
3	¿Cómo funciona Entity Framework Core?  
4	¿Cómo desplegarías una API .NET en Azure?  
5	¿Qué diferencia hay entre App Service y una máquina virtual?   
6	¿Qué es una arquitectura distribuida?   
7	¿Cómo dividirías una aplicación monolítica en microservicios?  
8	¿Cómo se comunican dos servicios .NET mediante HTTP?  
9	¿Qué diferencia hay entre comunicación síncrona y asíncrona?  
10	¿Cómo utilizarías RabbitMQ?  
11	¿Qué harías para conseguir una aplicación escalable y resiliente?   
12	¿Qué significa SOLID y cómo lo aplicas?  
13	¿Qué es DDD y qué es Arquitectura Hexagonal?   
14	¿Cómo implementarías logs, métricas y alertas en Azure?   
15	¿Cómo protegerías una aplicación desplegada en Azure?   
   
   
Entender como crear aplicaion de escritorio con el servicio que arranque y trabaje con ERP framework.  
   
1.  ESP32   
2.  FPGA микросхема внутри которой вы сами создаете свою схему.   
        VERILOG   
        VHDL   
Experiencia con OpenAI Agents SDK, LangGraph, CrewAI, AutoGen o herramientas similares.   
https://manfacter.com/empleo/applied-ai-engineer/   
   
https://www.celestia-tst.com/trabaja-con-nosotros   
Desarrollo en C/C++ para microcontroladores de bajo consumo,    
comunicaciones inalámbricas (NB-IoT, LTE-M, LoRaWAN, BLE) y actualización remota de dispositivos en campo.   

3. video sobre el deca !!!

https://lafuentegroup.com/contacto/#