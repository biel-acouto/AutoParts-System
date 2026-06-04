using System.Text;
using System.Text.Json.Serialization;
using AutoParts.Infrastructure.Data;
using AutoParts.Domain.Interfaces;
using AutoParts.Infrastructure.Repositories;
using AutoParts.Application.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------------------
// 1. CONFIGURAÇÃO DOS SERVIÇOS (DI - Injeção de Dependência)
// ----------------------------------------------------------------

// Habilita os Controllers e previne loops no retorno de JSON (Include)
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

// Configura o Swagger para documentar a API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "AutoParts API", Version = "v1" });
    
    // Adiciona o campo de "Authorize" no Swagger para testarmos o Token
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header usando o esquema Bearer. Exemplo: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// Configura o Banco de Dados PostgreSQL (Docker)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Registro das camadas para Clean Architecture
builder.Services.AddScoped<IPecaRepository, PecaRepository>();
builder.Services.AddScoped<AuthService>();

// Configura a Autenticação JWT
var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"] ?? "ChaveSuperSecretaDePeloMenos32Caracteres");
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

// 🌐 Configuração do CORS (Permite a conexão com a sua tela HTML)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ----------------------------------------------------------------
// 2. CONFIGURAÇÃO DO PIPELINE (Middleware)
// ----------------------------------------------------------------

var app = builder.Build();

// Ativa o Swagger se estiver em ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 🌐 Liberação do CORS para o navegador
// DEVE estar antes do UseAuthentication e UseAuthorization
app.UseCors("AllowAll");

// ESSENCIAL: A ordem aqui importa! Autenticação antes de Autorização.
app.UseAuthentication(); 
app.UseAuthorization();

// Faz o mapeamento das rotas dos seus Controllers
app.MapControllers();

app.Run();