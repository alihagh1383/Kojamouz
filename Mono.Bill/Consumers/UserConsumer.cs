using Confluent.Kafka;
using Mono.Bill.Data.Db;
using Mono.Share.Kafka;
using Newtonsoft.Json;

namespace Mono.Bill.Consumers
{
    public class UserConsumer : BackgroundService
    {
        private readonly IConsumer<string, string> _consumer;
        private readonly ILogger<UserConsumer> _logger;
        private readonly EventBus _eventBus;
        private readonly IServiceProvider _services;
        public UserConsumer(
            IConfiguration configuration, ILogger<UserConsumer> logger, EventBus eventBus, IServiceProvider services)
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
            _consumer.Subscribe(nameof(Events.User));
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
            var billdb = _services.CreateScope().ServiceProvider.GetService<BillDbContext>()!;
            switch (result.Message.Key)
            {
                case nameof(Events.User.Register):
                    {
                        var m = JsonConvert.DeserializeObject<Events.User.Register>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        await billdb.Bill_Wallets.AddAsync(new Data.WalletModel
                        {
                            Id = Guid.CreateVersion7(),
                            Balance = 0,
                            UserId = m.Id,
                        });
                        billdb.SaveChanges();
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
