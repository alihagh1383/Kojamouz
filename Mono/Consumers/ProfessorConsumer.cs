using Confluent.Kafka;
using Mono.Data.Institute.Db;
using Mono.External;
using Mono.Share.Kafka;
using Newtonsoft.Json;

namespace Mono.Consumers
{
    public class ProfessorConsumer : BackgroundService
    {
        private readonly IConsumer<string, string> _consumer;
        private readonly ILogger<ProfessorConsumer> _logger;
        private readonly EventBus _eventBus;
        private readonly IServiceProvider _services;
        public ProfessorConsumer(IConfiguration configuration, ILogger<ProfessorConsumer> logger, EventBus eventBus, IServiceProvider services)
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
            _consumer.Subscribe(nameof(Events.Professor));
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
                case nameof(Events.Professor.Add):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Professor.Add>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        db.Institute_Professors.Add(new Data.Institute.ProfessorModel
                        {
                            Family = m.Family,
                            Id = Guid.CreateVersion7(),
                            Name = m.Name,
                            NationalCodes = m.NationalCodes,
                            UserId = m.UserId,
                            InstituteId = m.InstituteID,
                        });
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
