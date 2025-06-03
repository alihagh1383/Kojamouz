using Confluent.Kafka;
using Mono.Institute.Data.Db;
using Mono.Share.Kafka;
using Newtonsoft.Json;

namespace Mono.Institute.Consumers
{
    public class CategoryConsumer : BackgroundService
    {
        private readonly IConsumer<string, string> _consumer;
        private readonly ILogger<CategoryConsumer> _logger;
        private readonly EventBus _eventBus;
        private readonly IServiceProvider _services;
        public CategoryConsumer(IConfiguration configuration, ILogger<CategoryConsumer> logger, EventBus eventBus, IServiceProvider services)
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
            _consumer.Subscribe(nameof(Events.Category));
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
                case nameof(Events.Category.Add):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Category.Add>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        db.Institute_Categories.Add(new Data.CategoryModel
                        {
                            Id = m.Id,
                            Name = m.Name,
                            Parent = m.Parent,
                            Image = m.Image,
                        });
                        db.SaveChanges();
                        break;
                    }
                case nameof(Events.Category.Edit):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Category.Edit>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        var Lr = db.Institute_Categories.FirstOrDefault(p => p.Id == m.Id);
                        if (Lr == null) { _logger.LogError("Topic {Topic} Message {Ofsset} Id Not In Database", result.Topic, result.Offset); return; }
                        Lr.Parent = m.Parent;
                        Lr.Name = m.Name;
                        Lr.Image = m.Image;
                        db.Institute_Categories.Update(Lr);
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
