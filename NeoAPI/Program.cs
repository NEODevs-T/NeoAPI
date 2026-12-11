
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

using NeoAPI.Models.Neo;
using NeoAPI.ModelsDOCIng;
using NeoAPI.Models.PolybaseBPCSVen;
using NeoAPI.Models.PolybaseBPCSCol;
using NeoAPI.Models.PolybaseBPCSCen;
using NeoAPI.Logic;
using NeoAPI.Extensions;
using NeoAPI.Models.SPI;
using NeoAPI.Models.Gespline;
using NeoAPI.Interface;
using NeoAPI.Logic.MaquinasGespline;
using NeoAPI.Logic.Reuniones;
using NeoAPI.RRHHModels;
using NeoAPI.Models.RRHHModels;
using NeoAPI.Models.Crp;


var builder = WebApplication.CreateBuilder(args);

// Agregar servicios al contenedor.

builder.Services.AddControllers();
builder.Services.AddScoped<IMaquinasGesplineLogic, MaquinasGesplineLogic>();
builder.Services.AddScoped<IReunionesLogic, ReunionesLogic>();


// Configuración de Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers().AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddDbContext<DbNeoIiContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Neo")), ServiceLifetime.Transient);
builder.Services.AddDbContext<DOCIngContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DOCIng")), ServiceLifetime.Transient);
builder.Services.AddDbContext<DbRRHHContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("UsrConexion")), ServiceLifetime.Transient);
builder.Services.AddDbContext<PolybaseBPCSVenContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("PolybaseVen")), ServiceLifetime.Transient);
builder.Services.AddDbContext<PolybaseBPCSColContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("PolybaseCol")), ServiceLifetime.Transient);
builder.Services.AddDbContext<PolybaseBPCSCenContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("PolybaseCen")), ServiceLifetime.Transient);
builder.Services.AddDbContext<DbSPIContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("SPI")), ServiceLifetime.Transient);
builder.Services.AddDbContext<GesplineContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Gespline")), ServiceLifetime.Transient);
builder.Services.AddDbContext<DbRegistNominaContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DbRegistNomina")));
builder.Services.AddDbContext<CrpContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Crp")), ServiceLifetime.Transient);

builder.Services.AddAutoMapper(typeof(Program));//Configurar mapeos de Profiles


// Configuración de autenticación JWT
var jwtKey = builder.Configuration["AppSettings:Token"];

if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException("No se ha configurado AppSettings:Token.");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        NameClaimType = ClaimTypes.Name,
        RoleClaimType = ClaimTypes.Role,
        ClockSkew = TimeSpan.FromMinutes(1)
    };
});

builder.Services.AddAuthorization();


var app = builder.Build();



// Configurar el flujo de solicitudes HTTP.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.useErrorHandlingMiddleware();
app.MapControllers();

app.Run();
