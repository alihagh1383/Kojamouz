using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mono.Share.Methods
{
    public static class DbAdd
    {
        public static IServiceCollection AddDbContextPool<T>(this IServiceCollection services, string From, IConfiguration configuration, bool Dev = true) where T : DbContext
        {
            services.AddDbContextPool<T>(o =>
            {
                IMongoDatabase mdb = null!;
                var provider = configuration.GetValue<string>("Provider", "mongodb").ToLower();
                if (provider == "mongodb")
                {
                    var con = configuration.GetConnectionString("MongoDB");
                    if (Dev)
                    {
                        con += "?proxyHost=127.0.0.1" +
                                "&proxyPort=12334";
                    }
                    var mongoClient = new MongoClient(con);
                    mdb = mongoClient.GetDatabase(From);
                }
                _ = provider switch
                {
                    "mongodb" => o.UseMongoDB(mdb.Client, From),
                    _ => throw new ArgumentException("Provider is ( SqlServer )"),
                };
                o.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                if (Dev) o.EnableSensitiveDataLogging();
            });
            return services;
        }
    }
}
