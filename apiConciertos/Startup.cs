using Microsoft.EntityFrameworkCore;
using apiConciertos.Data;
using apiConciertos.Repositories;
using Scalar.AspNetCore;

namespace apiConciertos;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddDbContext<ConciertosContext>(options =>
            options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<EventosRepository>();

        services.AddControllers();
        
        services.AddOpenApi();
        
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
                policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
        });
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseHttpsRedirection();

        app.UseCors("AllowAll");

        app.UseRouting();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            
            if (env.IsDevelopment())
            {
                endpoints.MapOpenApi();
                endpoints.MapScalarApiReference(options =>
                {
                    options
                        .WithTitle("API de Conciertos")
                        .WithTheme(ScalarTheme.Purple)
                        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
                });
            }
            
            endpoints.MapGet("/", async context =>
            {
                 context.Response.Redirect("/prod/scalar/v1");
            });
        });
    }
}