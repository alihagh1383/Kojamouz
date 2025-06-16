var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddMongoDBClient("Auth");

builder.AddKafkaProducer<string, object>("Kafka");

builder.InitAll(typeof(Program));

var app = builder.Build();

app.MapDefaultEndpoints();

app.InitAll();

app.Run();
