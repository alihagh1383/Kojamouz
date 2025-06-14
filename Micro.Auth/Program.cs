using Common.Event;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddMongoDBClient("Auth");

builder.AddKafkaProducer<string,UserRegisterEvent>("Kafka");

builder.InitAll(typeof(Program));

var app = builder.Build();

app.MapDefaultEndpoints();

app.InitAll();

app.Run();
