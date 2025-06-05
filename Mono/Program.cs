using Mono;
using Mono.Auth.Data.Db;
using Mono.External;
using Mono.Institute.Data.Db;
using Mono.Share.Kafka;
using System.Text.Json.Serialization;
var Dirs = new List<string> { Global.Files, Global.AuthFiles };
foreach (var Dir in Dirs) if (!Directory.Exists(Dir)) Directory.CreateDirectory(Dir);

// Load Env
Mono.Share.Methods.EnvFile.Load("Mono");

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add AutoMapper
builder.Services.AddAutoMapper(
    typeof(Mono.Auth.Asm),
    typeof(Mono.Student.Asm),
    typeof(Mono.Institute.Asm));
// Add Controllers
builder.Services.AddControllers()
    .AddApplicationPart(typeof(Mono.Auth.Asm).Assembly)
    .AddApplicationPart(typeof(Mono.Student.Asm).Assembly)
    .AddApplicationPart(typeof(Mono.Institute.Asm).Assembly)
    .AddJsonOptions(p => p.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Auth Add
MrX.Web.Auth.Jwt.AddJwtAuthentication(builder, "Kojamouz", true, secretKey: builder.Configuration["JWTKey"]);
// Add OpenApi  
Mono.Share.Methods.OpenAPI.AddOpenApi(builder.Services);
// Add DbContext 
Mono.Share.Methods.DbAdd.AddDbContextPool<AuthDbcontext>(builder.Services, "Auth", builder.Configuration, builder.Environment.IsDevelopment());
Mono.Share.Methods.DbAdd.AddDbContextPool<InstituteDbContext>(builder.Services, "Institute", builder.Configuration, builder.Environment.IsDevelopment());
// Add Cors
builder.Services.AddCors(p => p.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod()));
// Add Event Bus 
builder.Services.AddSingleton<KafkaProducerService>();
builder.Services.AddSingleton<EventBus>();
builder.Services.AddHostedService(p => p.GetService<EventBus>()!);
// Add Event Consumers
builder.Services.AddHostedService<Mono.Auth.Consumers.UserConsumer>();
builder.Services.AddHostedService<Mono.Institute.Consumers.CategoryConsumer>();
builder.Services.AddHostedService<Mono.Institute.Consumers.CourseConsumer>();
builder.Services.AddHostedService<Mono.Institute.Consumers.InstituteConsumer>();
builder.Services.AddHostedService<Mono.Institute.Consumers.LocationRangeConsumer>();
builder.Services.AddHostedService<Mono.Institute.Consumers.ProfessorConsumer>();
// Add Externals
builder.Services.AddSingleton<SMS_Hirosms>();

var app = builder.Build();
// Use Cors
app.UseCors();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
{
    // Map OpenApi
    Mono.Share.Methods.OpenAPI.MapOpenApi(app);
    // Map Scaler
    Mono.Share.Methods.Scalar.MapScaler(app);
}

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();


// Test Seed
{

    var sp = app.Services.CreateScope();
    var bus = sp.ServiceProvider.GetService<EventBus>()!;
    var ins = sp.ServiceProvider.GetService<InstituteDbContext>()!;
    var auth = sp.ServiceProvider.GetService<AuthDbcontext>()!;

    if (!auth.Auth_Users.Any(p => p.Username == "admin"))
        bus.AddEvent(new Mono.Events.User.Register() { Id = Global.AdminGuid, Username = "admin", Password = "dgfhghliufcjhmjvjythgc hgvchgchngbfc hngnbfvhngx hmgchgv gnhgnbvhg" });
    if (!ins.Institute_LocationRanges.Any())
        bus.AddEvent(new Mono.Events.LocationRange.Add() { Id = Guid.CreateVersion7(), LocationType = Mono.Share.Types.LocationType.Continent, Name = "برو بابا", });
    if (!ins.Institute_Categories.Any())
        bus.AddEvent(new Mono.Events.Category.Add() { Name = "testt ", Id = Guid.CreateVersion7() });

}
app.Run();
