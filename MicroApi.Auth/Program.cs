using Micro.Share;
using MicroApi.Auth.V1.Db;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MrX.Web.Extension;

var builder = WebApplication.CreateBuilder(args);

// Aspire
builder.AddServiceDefaults();

// Add Mongo
Micro.Methods.Db.AddDbContextPool<MongoDbContext>(builder.Services, "test", builder.Configuration, false);

// Init ALL 
Micro.Methods.Init.InitAll(builder, typeof(Program));

var app = builder.Build();

// Aspire
app.MapDefaultEndpoints();

// Init ALL
Micro.Methods.Init.InitAll(app);

{
    var sp = app.Services.CreateScope().ServiceProvider;
    var db = sp.GetService<MongoDbContext>()!;
    if (!db.Auth_Users.Any(p => p.Username == "admin"))
    {
        var user = new MicroApi.Auth.V1.DbModels.UserModel
        {
            Id = Global.AdminGuid,
            Username = "admin",
            HashPassword = MrX.Web.Security.PasswordHash.Hash("gghjkloplikujyhbgnjmklioyutythgbhnjukyiokuthtgbhnjukyiloyuyjhtbgnjukyiokujyhtghyjukyiokyuyjhtjukiujyhttyjukiujyhtgthryj")
        };
        user = db.Auth_Users.Add(user).Entity;
        db.SaveChanges();
    }
}
app.Run();