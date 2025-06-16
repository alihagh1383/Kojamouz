var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddMongoDB("MongoDB").WithDataBindMount(Path.Combine(AppContext.BaseDirectory, "Db")).WithLifetime(ContainerLifetime.Persistent);
var ka = builder.AddKafka("Kafka").WithDataBindMount(Path.Combine(AppContext.BaseDirectory, "Kafka")).WithLifetime(ContainerLifetime.Persistent);
/////////////////////////////////////////////////////////////////////////////////////////////
var auth = builder.AddProject<Projects.Micro_Auth>("micro-auth")
    .AsHttp2Service()
    .WithReference(db.AddDatabase("AuthDB")).WaitFor(db)
    .WithReference(ka).WaitFor(ka);

var institute = builder.AddProject<Projects.Micro_Institute>("micro-institute")
    .AsHttp2Service()
    .WithReference(db.AddDatabase("InstituteDB")).WaitFor(db)
    .WithReference(ka).WaitFor(ka);
/////////////////////////////////////////////////////////////////////////////////////////////
builder.AddProject<Projects.Micro_Auth_Test>("micro-auth-test").WithParentRelationship(auth).WithReference(auth).WaitFor(auth);
builder.AddProject<Projects.Micro_Institute_Test>("micro-institute-test").WithParentRelationship(institute).WithReference(institute).WaitFor(institute);
/////////////////////////////////////////////////////////////////////////////////////////////
builder.Build().Run();
