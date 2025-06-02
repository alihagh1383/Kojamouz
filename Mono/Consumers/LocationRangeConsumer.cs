using Confluent.Kafka;
using Mono.Data.Institute.Db;
using Mono.External;
using Mono.Share.Kafka;
using Newtonsoft.Json;

namespace Mono.Consumers
{
    public class LocationRangeConsumer : BackgroundService
    {
        private readonly IConsumer<string, string> _consumer;
        private readonly ILogger<LocationRangeConsumer> _logger;
        private readonly EventBus _eventBus;
        private readonly IServiceProvider _services;
        public LocationRangeConsumer(IConfiguration configuration, ILogger<LocationRangeConsumer> logger, EventBus eventBus, IServiceProvider services)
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
            _consumer.Subscribe(nameof(Events.LocationRange));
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
            var db = _services.CreateScope().ServiceProvider.GetService<InstituteDbContext>()!;
            switch (result.Message.Key)
            {
                case nameof(Events.LocationRange.Add):
                    {
                        var m = JsonConvert.DeserializeObject<Events.LocationRange.Add>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        db.Institute_LocationRanges.Add(new Data.Institute.LocationRangeModel
                        {
                            Id = m.Id,
                            LocationType = m.LocationType,
                            Name = m.Name,
                            Parent = m.Parent
                        });
                        db.SaveChanges();
                        break;
                    }
                case nameof(Events.LocationRange.Edit):
                    {
                        var m = JsonConvert.DeserializeObject<Events.LocationRange.Edit>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        var Lr = db.Institute_LocationRanges.FirstOrDefault(p => p.Id == m.Id);
                        if (Lr == null) { _logger.LogError("Topic {Topic} Message {Ofsset} Id Not In Database", result.Topic, result.Offset); return; }
                        Lr.Parent = m.Parent;
                        Lr.Name = m.Name;
                        Lr.LocationType = m.LocationType;
                        db.Institute_LocationRanges.Update(Lr);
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
