using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Driver;
using Newtonsoft.Json.Converters;

public static class Init
{
    extension(IServiceCollection services)
    {
        public void InitAllServices(Type @base, IConfiguration configuration)
        {

            services.AddAutoMapper(@base);
            services.AddControllers().AddNewtonsoftJson(s => { s.SerializerSettings.Converters.Add(new StringEnumConverter()); });
            Documenting.AddDocumenting(services);
            services.AddCors(p => p.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod()));
            
        }
    }
    extension(IHostApplicationBuilder builder)
    {
        public void InitAll(Type @base)
        {
            MrX.Web.Auth.Jwt.AddJwtAuthentication(builder, "Kojamouz", true, secretKey: builder.Configuration["JWTKey"]);
            builder.Services.InitAllServices(@base, builder.Configuration);
        }
    }
    extension(WebApplication app)
    {
        public void InitAll()
        {
            app.UseCors();
            Documenting.MapDocumenting(app);
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.MapGet("/", () => "Hello World!");
        }
    }
}
