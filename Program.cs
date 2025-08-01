// Crea el builder de la aplicación web. Es el "constructor" en el Builder Pattern.
// `args` normalmente vienen de la línea de comandos; permiten pasar configuraciones/flags al iniciar.
var builder = WebApplication.CreateBuilder(args);

// ----------------------
// Registro de servicios
// ----------------------
// En el esquema tradicional MVC esto sería parte de ConfigureServices.
// Aquí se agregan al contenedor de inyección de dependencias los servicios que la app necesitará.

// Agrega la capacidad de explorar endpoints para OpenAPI/Swagger (metadatos de los endpoints).
builder.Services.AddEndpointsApiExplorer();

// Agrega el generador de Swagger/OpenAPI. Esto habilita la generación automática de la documentación
// interactiva de la API. En MVC clásico se haría algo similar en Startup con AddSwaggerGen().
builder.Services.AddSwaggerGen();

// Construye la aplicación concreta una vez que se han registrado los servicios y configuraciones.
// Esto produce la instancia final de `WebApplication` que tiene el pipeline y todo armado.
var app = builder.Build();

// --------------------------------------------------
// Configuración del HTTP request pipeline (pipeline).
// --------------------------------------------------
// El *pipeline* es la cadena de procesamiento por la que pasa cada petición HTTP.
// Está compuesto por *middleware*, que son piezas de código (como filtros) que pueden:
//  - Inspeccionar/modificar la solicitud o respuesta.
//  - Decidir si seguir con el siguiente componente.
//  - Hacer cosas antes y después del siguiente middleware.
// Ejemplos: redireccionar a HTTPS, autenticación, logging, manejo de errores, Swagger UI, etc.

// Solo si el ambiente es de desarrollo, se habilita Swagger.
// `app.Environment.IsDevelopment()` detecta si se corre en entorno de desarrollo.
if (app.Environment.IsDevelopment())
{
    // Middleware que expone el JSON de la especificación OpenAPI.
    app.UseSwagger();

    // Middleware que sirve la interfaz web interactiva de Swagger (documentación navegable).
    app.UseSwaggerUI();
}

// Middleware que fuerza redirección de HTTP a HTTPS. Es una capa en el pipeline que intercepta
// solicitudes no seguras y las redirige hacia la versión segura.
app.UseHttpsRedirection();

// Datos de ejemplo: arreglo de descripciones de clima.
// Esto no es parte del pipeline, es solo un dato estático para construir el resultado del endpoint.
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

// ------------------------
// Endpoint raíz personalizado
// ------------------------
// Aquí definimos qué pasa si alguien va a "/".
// En ASP clásico hacías Response.Redirect; en Minimal API usas `Results.Redirect`,
// que construye una respuesta HTTP (implementando IResult) que el framework
// va a ejecutar. Es como estar "sentado en el webserver" decidiendo la respuesta.
app.MapGet("/", () => Results.Redirect("/swagger")); // redirección 302 temporal a la UI de Swagger.

// Define un endpoint HTTP GET minimalista en la ruta "/weatherforecast".
// Esto es característico de las Minimal APIs: en lugar de tener un controlador separado,
// se define inline directamente en Program.cs.
app.MapGet("/weatherforecast", () =>
{
    // Crea un arreglo de 5 pronósticos (del día siguiente en adelante).
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            // Usa DateOnly para representar solo fecha (sin tiempo), construyendo a partir de la fecha actual + días.
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),

            // Genera temperatura aleatoria entre -20 y 54 grados Celsius.
            Random.Shared.Next(-20, 55),

            // Escoge aleatoriamente una descripción del arreglo summaries.
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray(); // Convierte la secuencia en arreglo.

    return forecast; // Devuelve el arreglo como respuesta. En Minimal API se serializa automáticamente a JSON.
})
// Nombra el endpoint (útil para referenciarlo, e.g., con enlaces generados). Similar a poner un nombre a una acción en MVC.
.WithName("GetWeatherForecast")

// Habilita que este endpoint participe en la generación de documentación OpenAPI (Swagger).
.WithOpenApi();

// Inicia el servidor y comienza a escuchar peticiones según la configuración y el pipeline definido.
app.Run();

// --------------------------
// Definición de tipo record
// --------------------------
// `record` es una característica de C# moderna (desde C# 9) que define un tipo inmutable
// con comportamiento de valor (comparación por contenido) más conveniente. Es común para DTOs.
// Aquí define un tipo `WeatherForecast` con tres propiedades y una propiedad calculada.
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    // Propiedad calculada que convierte de Celsius a Fahrenheit.
    // No se almacena; se calcula al acceder. Usa expresión lambda simplificada.
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
