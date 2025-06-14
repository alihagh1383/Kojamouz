using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddMongoDB("MongoDB")
    .WithLifetime(ContainerLifetime.Persistent);

var ka = builder.AddKafka("Kafka");

builder.AddProject<Projects.Micro_Auth>("micro-auth")
    .WithReference(db.AddDatabase("Auth"))
    .WaitFor(db)
    .WithReference(ka)
    .WaitFor(ka)
    //.WithEnvironment("ConnectionStrings__MongoDB", "mongodb://localhost:27017/")
    ;

builder.Build().Run();
