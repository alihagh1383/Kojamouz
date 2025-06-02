using AutoMapper;
using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Mono.Data.Institute.Db;
using Mono.Share.Kafka;
using Newtonsoft.Json;

namespace Mono.Consumers
{
    public class InstituteConsumer : BackgroundService
    {
        private readonly IConsumer<string, string> _consumer;
        private readonly ILogger<InstituteConsumer> _logger;
        private readonly EventBus _eventBus;
        private readonly IServiceProvider _services;
        public InstituteConsumer(IConfiguration configuration, ILogger<InstituteConsumer> logger, EventBus eventBus, IServiceProvider services)
        {
            _logger = logger;
            _eventBus = eventBus;
            _services = services;
            var consumerConfig = new ConsumerConfig
            {
                GroupId = configuration["Kafka:Gid"],
                AutoOffsetReset = AutoOffsetReset.Earliest,
                SecurityProtocol = SecurityProtocol.SaslPlaintext,
                SaslMechanism = SaslMechanism.Plain,
                BootstrapServers = configuration["Kafka:BootstrapServers"],
                SaslUsername = configuration["Kafka:Username"],
                SaslPassword = configuration["Kafka:Password"],
                LogConnectionClose = false
            };
            _consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var tik = TimeSpan.FromTicks(1);
            _consumer.Subscribe(nameof(Events.Institute));
            _logger.LogInformation($"Sub To {string.Join(',', _consumer.Subscription)}");
            await Task.Yield();
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = _consumer.Consume(stoppingToken);
                    await ProcessKafkaMessage(consumeResult);

                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error processing Kafka message: {ex.Message}");
                }
            }
            _consumer.Close();
        }

        public async Task ProcessKafkaMessage(ConsumeResult<string, string> result)
        {
            var sp = _services.CreateScope().ServiceProvider;
            var db = sp.GetService<InstituteDbContext>()!;
            var mapper = sp.GetService<IMapper>()!;
            switch (result.Message.Key)
            {
                case nameof(Events.Institute.Register):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Institute.Register>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        db.Institute_Institutes.Add(mapper.Map<Data.Institute.InstituteModel>(m));
                        db.SaveChanges();
                        break;
                    }
                case nameof(Events.Institute.UploadFile):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Institute.UploadFile>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        var I = db.Institute_Institutes.FirstOrDefault(p => p.Id == m.InstituteId);
                        if (I == null) { _logger.LogError("Topic {Topic} Message {Ofsset} Id Not In Database", result.Topic, result.Offset); return; }
                        I.Files.Add(m.FileId);
                        db.Institute_Institutes.Update(I);
                        db.SaveChanges();
                        break;
                    }
                case nameof(Events.Institute.Verify):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Institute.Verify>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        var I = db.Institute_Institutes.FirstOrDefault(p => p.Id == m.InstituteId);
                        if (I == null) { _logger.LogError("Topic {Topic} Message {Ofsset} Id Not In Database", result.Topic, result.Offset); return; }
                        sp.GetService<EventBus>()!.AddEvent(new Events.User.AddRoule() { Roule = Global.InstituteRoule, UserId = I.UserId });
                        I.Veryify = true;
                        db.Institute_Institutes.Update(I);
                        db.SaveChanges();
                        break;
                    }
                default:
                    _logger.LogError("Topic {Topic} Message Not Valid", result.Topic);
                    break;
            }
            await Task.CompletedTask;
        }
    }
}
