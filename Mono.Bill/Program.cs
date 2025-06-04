using Mono.Bill.Data.Db;
using Mono.Share.Kafka;

// Load Env
Mono.Share.Methods.EnvFile.Load("Bill");

var builder = WebApplication.CreateBuilder(args);

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(Mono.Bill.Asm));

// Add Controllers
builder.Services.AddControllers();

// Add Razor
builder.Services.AddRazorPages();

// Add Blazor 
builder.Services.AddServerSideBlazor();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Auth Add
MrX.Web.Auth.Jwt.AddJwtAuthentication(builder, "Kojamouz", true, secretKey: builder.Configuration["JWTKey"]);

// Add OpenApi  
Mono.Share.Methods.OpenAPI.AddOpenApi(builder.Services);

// Add DbContext 
Mono.Share.Methods.DbAdd.AddDbContextPool<BillDbContext>(builder.Services, "Bill", builder.Configuration, builder.Environment.IsDevelopment());

// Add Cors
builder.Services.AddCors(p => p.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod()));

// Add Event Bus 
builder.Services.AddSingleton<KafkaProducerService>();
builder.Services.AddSingleton<EventBus>();
builder.Services.AddHostedService(p => p.GetService<EventBus>()!);

// Add Event Consumers
builder.Services.AddHostedService<Mono.Bill.Consumers.CourseConsumer>();
builder.Services.AddHostedService<Mono.Bill.Consumers.ShoppingCardConsumer>();
builder.Services.AddHostedService<Mono.Bill.Consumers.UserConsumer>();
builder.Services.AddHostedService<Mono.Bill.Consumers.WalletConsumer>();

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

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapStaticAssets();

app.MapRazorPages().WithStaticAssets();

app.MapBlazorHub();

app.Run();
