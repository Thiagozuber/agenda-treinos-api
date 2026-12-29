using System.Text;
using AgendaTreinos.Api.Data;
using AgendaTreinos.Api.Domain;
using AgendaTreinos.Api.Dtos;
using AgendaTreinos.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Server=localhost,1433;Database=AgendaTreinos;User Id=sa;Password=SenhaForte123!;TrustServerCertificate=True";

builder.Services.AddDbContext<AgendaTreinosDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<TreinoService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Agenda de Treinos API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Informe o token obtido em POST /api/auth/login"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = Array.Empty<string>()
    });
});

var jwtKey = builder.Configuration["Jwt:Key"] ?? "chave-de-demonstracao-troque-em-producao-123456";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "agenda-treinos-api",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "agenda-treinos-clientes",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Middleware simples de erro padronizado para exceções não tratadas.
app.Use(async (context, next) =>
{
    try { await next(); }
    catch (Exception)
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new ErroResponse("Erro interno inesperado."));
    }
});

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// Em desenvolvimento/demonstração, EnsureCreated evita exigir migrations.
// Em produção, o caminho correto é gerar migrations do EF Core.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AgendaTreinosDbContext>();
    // No docker-compose o SQL Server pode demorar a aceitar conexão.
    for (var tentativa = 1; ; tentativa++)
    {
        try { db.Database.EnsureCreated(); break; }
        catch when (tentativa < 15) { Thread.Sleep(TimeSpan.FromSeconds(2)); }
    }
    if (!db.Exercicios.Any())
    {
        db.Exercicios.AddRange(
            new Exercicio { Nome = "Supino reto com barra", GrupoMuscular = "Peito", Equipamento = "Barra" },
            new Exercicio { Nome = "Supino inclinado com halteres", GrupoMuscular = "Peito", Equipamento = "Halteres" },
            new Exercicio { Nome = "Agachamento livre", GrupoMuscular = "Pernas", Equipamento = "Barra" },
            new Exercicio { Nome = "Leg press", GrupoMuscular = "Pernas", Equipamento = "Máquina" },
            new Exercicio { Nome = "Remada curvada", GrupoMuscular = "Costas", Equipamento = "Barra" },
            new Exercicio { Nome = "Puxada alta", GrupoMuscular = "Costas", Equipamento = "Polia" });
        db.SaveChanges();
    }
}

app.Run();
