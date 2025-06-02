using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Mono;
using Mono.Consumers;
using Mono.Data.Auth.Db;
using Mono.Data.Bill.Db;
using Mono.Data.Institute.Db;
using Mono.External;
using Mono.Share.Kafka;
using System.Reflection;
var Dirs = new List<string> { Global.Files, Global.AuthFiles };
foreach (var Dir in Dirs) if (!Directory.Exists(Dir)) Directory.CreateDirectory(Dir);

// Load Env
Mono.Share.Methods.EnvFile.Load("Mono");

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(Program));
// Add Controllers
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
// Auth Add
MrX.Web.Auth.Jwt.AddJwtAuthentication(builder, "Kojamouz", true, secretKey: builder.Configuration["JWTKey"]);
// Add OpenApi  
Mono.Share.Methods.OpenAPI.AddOpenApi(builder.Services);
// Add DbContext 
Mono.Share.Methods.DbAdd.AddDbContextPool<AuthDbcontext>(builder.Services, "Auth", builder.Configuration, builder.Environment.IsDevelopment());
Mono.Share.Methods.DbAdd.AddDbContextPool<InstituteDbContext>(builder.Services, "Institute", builder.Configuration, builder.Environment.IsDevelopment());
Mono.Share.Methods.DbAdd.AddDbContextPool<BillDbContext>(builder.Services, "Bill", builder.Configuration, builder.Environment.IsDevelopment());
// Add Cors
builder.Services.AddCors(p => p.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod()));
// Add Event Bus 
builder.Services.AddSingleton<KafkaProducerService>();
builder.Services.AddSingleton<EventBus>();
builder.Services.AddHostedService(p => p.GetService<EventBus>()!);
// Add Event Consumers
builder.Services.AddHostedService<UserConsumer>();
builder.Services.AddHostedService<SMSConsumer>();
builder.Services.AddHostedService<CourseConsumer>();
builder.Services.AddHostedService<ShoppingCardConsumer>();
builder.Services.AddHostedService<InstituteConsumer>();
builder.Services.AddHostedService<ProfessorConsumer>();
builder.Services.AddHostedService<LocationRangeConsumer>();
builder.Services.AddHostedService<CategoryConsumer>();
builder.Services.AddHostedService<WalletConsumer>();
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

app.UseAuthorization();

app.MapControllers();


// Test Seed
{

    var sp = app.Services.CreateScope();
    var bus = sp.ServiceProvider.GetService<EventBus>()!;

    var auth = sp.ServiceProvider.GetService<AuthDbcontext>()!;
    if (!auth.Auth_Users.Any(p => p.Username == "admin"))
        auth.Auth_Users.Add(new Mono.Data.Auth.UserModel { Username = "admin" }.SetPassword("dgfhghliufcjhmjvjythgc hgvchgchngbfc hngnbfvhngx hmgchgv gnhgnbvhg"));
    auth.SaveChanges();

    var ins = sp.ServiceProvider.GetService<InstituteDbContext>()!;
    if (!ins.Institute_LocationRanges.Any())
        bus.AddEvent(new Mono.Events.LocationRange.Add()
        {
            Id = Guid.CreateVersion7(),
            LocationType = Mono.Share.Types.LocationType.Continent,
            Name = "برو بابا",
        });



}
app.Run();
