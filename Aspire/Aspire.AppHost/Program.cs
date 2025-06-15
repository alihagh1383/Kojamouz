var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddMongoDB("MongoDB")
    .WithDataBindMount(Path.Combine(AppContext.BaseDirectory, "Db"))
    .WithLifetime(ContainerLifetime.Persistent);

var ka = builder.AddKafka("Kafka")
    .WithDataBindMount(Path.Combine(AppContext.BaseDirectory, "Kafka"))
    .WithLifetime(ContainerLifetime.Persistent);

builder.AddProject<Projects.Micro_Auth>("micro-auth")
    .AsHttp2Service()
    .WithReference(db.AddDatabase("Auth"))
    .WaitFor(db)
    .WithReference(ka)
    .WaitFor(ka)
    //.WithEnvironment("ConnectionStrings__MongoDB", "mongodb://localhost:27017/")
    ;

builder.Build().Run();
