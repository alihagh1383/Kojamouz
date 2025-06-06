using Mono;
using Mono.Auth.Data.Db;
using Mono.Auth.External;
using Mono.Share.Kafka;
using Newtonsoft.Json.Converters;

var Dirs = new List<string> { Global.Files, Global.AuthFiles };
foreach (var Dir in Dirs) if (!Directory.Exists(Dir)) Directory.CreateDirectory(Dir);

// Load Env
Mono.Share.Methods.EnvFile.Load("Auth");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddControllers().AddNewtonsoftJson(s => { s.SerializerSettings.Converters.Add(new StringEnumConverter()); });

// Auth Add
MrX.Web.Auth.Jwt.AddJwtAuthentication(builder, "Kojamouz", true, secretKey: builder.Configuration["JWTKey"]);

// Add OpenApi  
Mono.Share.Methods.OpenAPI.AddOpenApi(builder.Services);

// Add DbContext 
Mono.Share.Methods.DbAdd.AddDbContextPool<AuthDbcontext>(builder.Services, "Auth", builder.Configuration, builder.Environment.IsDevelopment());

// Add Cors
builder.Services.AddCors(p => p.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod()));
builder.Services.AddCors(p => p.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod()));

// Add Event Bus 
builder.Services.AddSingleton<KafkaProducerService>();
builder.Services.AddSingleton<EventBus>();
builder.Services.AddHostedService(p => p.GetService<EventBus>()!);

// Add Event Consumers
builder.Services.AddHostedService<Mono.Auth.Consumers.UserConsumer>();
builder.Services.AddHostedService<Mono.Auth.Consumers.InstituteConsumer>();
builder.Services.AddHostedService<Mono.Auth.Consumers.LocationRangeConsumer>();
builder.Services.AddHostedService<Mono.Auth.Consumers.ProfessorConsumer>();
builder.Services.AddHostedService<Mono.Auth.Consumers.SMSConsumer>();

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


app.MapGet("/", () => "Hello World!");

// Test Seed
{
    var sp = app.Services.CreateScope();
    var bus = sp.ServiceProvider.GetService<EventBus>()!;
    var auth = sp.ServiceProvider.GetService<AuthDbcontext>()!;

    if (!auth.Datas.Any()) { auth.Datas.Add(new Mono.Auth.Data.DataModel { Id = 0, LocationRanges = [] }); auth.SaveChanges(); }
    if (!auth.Auth_Users.Any(p => p.Username == "admin")) bus.AddEvent(new Mono.Events.User.Register() { Id = Global.AdminGuid, Username = "admin", Password = "dgfhghliufcjhmjvjythgc hgvchgchngbfc hngnbfvhngx hmgchgv gnhgnbvhg" });
    if (!auth.Datas.First().LocationRanges.Any()) bus.AddEvent(new Mono.Events.LocationRange.Add() { Id = Guid.CreateVersion7(), LocationType = Mono.Share.Types.LocationType.Continent, Name = "برو بابا", });
}
app.Run();
