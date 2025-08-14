using Ecommerce.Api.Data;
using Ecommerce.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var cfg = builder.Configuration;

// Swagger
services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

// Controllers
services.AddControllers();

// CORS (ajuste origens para seu front Angular)
services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// DI: ConnectionFactory e Repos
services.AddSingleton<IMySqlConnectionFactory>(_ =>
    new MySqlConnectionFactory(cfg.GetConnectionString("Default")!));
services.AddScoped<IProductRepository, ProductRepository>();
services.AddScoped<IDepartmentRepository, DepartmentRepository>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");
app.MapControllers();

// Redirect root to Swagger UI to avoid 404 on VS auto-open
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();
