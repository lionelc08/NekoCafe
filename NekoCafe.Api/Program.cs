using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using NekoCafeAPI.Data;
using NekoCafeAPI.Services;

AppContext.SetSwitch("Microsoft.AspNetCore.Mvc.ApiExplorer.IsEnhancedModelMetadataSupported", true);

AppContext.SetSwitch("System.Globalization.Invariant", false);
var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5077");

builder.Services.AddControllers();

builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<BitacoraService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<RazaService>();
builder.Services.AddScoped<GatoService>();
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<ReservaService>();
builder.Services.AddScoped<AdopcionService>();
builder.Services.AddScoped<ProductoService>();
builder.Services.AddScoped<PedidoService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<BitacoraConsultaService>();
builder.Services.AddScoped<AlertaService>();
builder.Services.AddScoped<ReporteService>();
builder.Services.AddScoped<PublicoService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("NekoCafeWeb", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseCors("NekoCafeWeb");
app.UseStaticFiles();

// Sirve las imágenes de NekoCafe.Api/Resources en http://localhost:5077/Resources/...
// (la base de datos guarda rutas como "Resources\Razas\siames.jpg").
var carpetaResources = Path.Combine(builder.Environment.ContentRootPath, "Resources");
if (Directory.Exists(carpetaResources))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(carpetaResources),
        RequestPath = "/Resources"
    });
}
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();