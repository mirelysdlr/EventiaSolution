using EventiaSolution.Infrastructure.Data;
using EventiaSolution.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);


        builder.Services.AddDbContext<EventiaSolutionApplicationContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
        );

        builder.Services.AddScoped<UnitOfWork>();

        builder.Services.AddScoped<ActividadRepository>();
        builder.Services.AddScoped<EventoRepository>();
        builder.Services.AddScoped<ComentarioRepository>();
        builder.Services.AddScoped<InvitadoRepository>();
        builder.Services.AddScoped<MesaRepository>();
        builder.Services.AddScoped<NotificacionRepository>();
        builder.Services.AddScoped<PartidaRepository>();
        builder.Services.AddScoped<ProveedorRepository>();
        builder.Services.AddScoped<TareaRepository>();
        builder.Services.AddScoped<UsuarioRepository>();

        builder.Services.AddControllers();

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "EventiaSolution API",
                Version = "v1",
                Description = "API para la gestión de eventos con EventiaSolution"
            });
        });


        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend",
                policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
        });

        var app = builder.Build();


        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "EventiaSolution API v1");
                c.RoutePrefix = string.Empty; // Swagger en raíz
            });
        }

        app.UseHttpsRedirection();

        // Aplicar CORS
        app.UseCors("AllowFrontend");

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}