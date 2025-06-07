using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Micro.Methods
{
    public static class Init
    {
        extension(IServiceCollection services)
        {
            public void InitAllServices(Type Base)
            {
                services.AddAutoMapper(Base);
                services.AddControllers().AddNewtonsoftJson(s => { s.SerializerSettings.Converters.Add(new StringEnumConverter()); });
                Documenting.AddDocumenting(services);
                services.AddCors(p => p.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod()));
                Events.AddEveentBus(services);
            }
        }
        extension(IHostApplicationBuilder builder)
        {
            public void InitAll(Type Base)
            {

                Env.ReplaceFrom(builder.Configuration, Base.Assembly.ManifestModule.Name.Replace(".", "").Replace("dll", ""));
                MrX.Web.Auth.Jwt.AddJwtAuthentication(builder, "Kojamouz", true, secretKey: builder.Configuration["JWTKey"]);
                builder.Services.InitAllServices(Base);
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
}
