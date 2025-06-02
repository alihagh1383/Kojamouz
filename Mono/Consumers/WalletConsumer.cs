using Confluent.Kafka;
using Mono.Data.Bill.Db;
using Mono.External;
using Mono.Share.Kafka;
using Newtonsoft.Json;

namespace Mono.Consumers
{
    public class WalletConsumer : BackgroundService
    {
        private readonly IConsumer<string, string> _consumer;
        private readonly ILogger<WalletConsumer> _logger;
        private readonly EventBus _eventBus;
        private readonly IServiceProvider _services;
        public WalletConsumer(IConfiguration configuration, ILogger<WalletConsumer> logger, EventBus eventBus, IServiceProvider services)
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
            _consumer.Subscribe(nameof(Events.Wallet));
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
            var db = _services.CreateScope().ServiceProvider.GetService<BillDbContext>()!;
            switch (result.Message.Key)
            {
                case nameof(Events.Wallet.SubmitExternalPayment):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Wallet.SubmitExternalPayment>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        var Lr = db.Bill_Wallets.FirstOrDefault(p => p.Id == m.WalletId);
                        if (Lr == null) { _logger.LogError("Topic {Topic} Message {Ofsset} Id Not In Database", result.Topic, result.Offset); return; }
                        Lr.Transitions.Add(new Data.Bill.Transition
                        {
                            DateTime = DateTime.Now,
                            Amount = m.Amount,
                            Description = m.Description,
                            From = $"{m.CardPan}({m.CardHash}) > {m.RefId}",
                            IsOut = false,
                            For = "Add Balance"
                        });
                        Lr.Balance += m.Amount;
                        db.Bill_Wallets.Update(Lr);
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
