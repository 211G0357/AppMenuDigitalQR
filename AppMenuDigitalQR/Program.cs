using AppMenuDigitalQR.Hubs;
using AppMenuDigitalQR.Models.Entities;
using AppMenuDigitalQR.Repositories;
using AppMenuDigitalQR.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var cs = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(x => x.TokenValidationParameters =
        new TokenValidationParameters
        {
            ClockSkew = TimeSpan.Zero,
            ValidateAudience = true,
            ValidateIssuer = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"] ?? ""))
        });


// Conexión a BD
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<MenusdigitalesContext>(x =>
    x.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

//builder.Services.AddAutoMapper(config =>
//{
//    config.AddProfile<MappingProfile>();
//});






builder.Services.AddAuthorization();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUsuariosRepository, UsuariosRepository>();


builder.Services.AddScoped<IUsuariosService, UsuariosService>();
builder.Services.AddScoped<IEmailService, EmailService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddSignalR();
builder.Services.AddControllers();


var app = builder.Build();

app.UseCors("AllowAll");
app.MapHub<SolicitudesHub>("/hubs/solicitudes");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseFileServer();
app.Run();
