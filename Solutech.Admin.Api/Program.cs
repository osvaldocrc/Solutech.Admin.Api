using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Solutech.Admin.Api.Custom;
using Solutech.Admin.Api.Models;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

/// <summary>
/// Configuración de servicios y dependencias para la aplicación.
/// </summary>

// Agrega servicios de controladores MVC
builder.Services.AddControllers();

// Configuración de Swagger/OpenAPI para documentación de la API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Incluir comentarios XML generados para los métodos y clases
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

// Configuración del contexto de base de datos usando SQL Server
builder.Services.AddDbContext<SolutechContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CadenaSql")));

// Registro de servicios personalizados como singleton
builder.Services.AddSingleton<Utilidades>();

// Configuración de autenticación JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

// Configuración de CORS para permitir todas las solicitudes
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// Evita problemas de referencias circulares en JSON
builder.Services.AddControllers()
    .AddJsonOptions(x =>
        x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
    );

// Construcción de la aplicación
var app = builder.Build();

/// <summary>
/// Configuración del pipeline de solicitudes HTTP.
/// </summary>
if (app.Environment.IsDevelopment())
{
    // Habilita Swagger en entorno de desarrollo
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Habilita CORS con la política definida
app.UseCors("AllowAll");

// Habilita autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

// Middleware centralizado de manejo de errores
app.UseMiddleware<ErrorHandlerMiddleware>();

// Mapea los controladores a rutas
app.MapControllers();

// Ejecuta la aplicación
app.Run();
