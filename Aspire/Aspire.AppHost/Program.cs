var builder = DistributedApplication.CreateBuilder(args);

//var apiService = builder.AddProject<Projects.Aspire_ApiService>("apiservice");

//builder.AddProject<Projects.Aspire_Web>("webfrontend")
//    .WithExternalHttpEndpoints()
//    .WithReference(apiService)
//    .WaitFor(apiService);

builder.AddProject<Projects.MicroApi_Auth>("microapi-auth");

//var apiService = builder.AddProject<Projects.Aspire_ApiService>("apiservice");

//builder.AddProject<Projects.Aspire_Web>("webfrontend")
//    .WithExternalHttpEndpoints()
//    .WithReference(apiService)
//    .WaitFor(apiService);

builder.Build().Run();
