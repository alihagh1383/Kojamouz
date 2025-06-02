using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Mono.Data.Bill.Db;
using Mono.Data.Institute.Db;
using Mono.Share.Kafka;
using Newtonsoft.Json;

namespace Mono.Consumers
{
    public class ShoppingCardConsumer : BackgroundService
    {
        private readonly IConsumer<string, string> _consumer;
        private readonly ILogger<ShoppingCardConsumer> _logger;
        private readonly EventBus _eventBus;
        private readonly IServiceProvider _services;
        public ShoppingCardConsumer(IConfiguration configuration, ILogger<ShoppingCardConsumer> logger, EventBus eventBus, IServiceProvider services)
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
            _consumer.Subscribe(nameof(Events.ShoppingCard));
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
                case nameof(Events.ShoppingCard.New):
                    {
                        var m = JsonConvert.DeserializeObject<Events.ShoppingCard.New>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        db.Bill_ShoppingCards.Add(new Data.Bill.ShoppingCardModel
                        {
                            Id = m.Id,
                            UserId = m.UserId,
                            WalletId = db.Bill_Wallets.First(p => p.UserId == m.UserId).Id,
                        });
                        db.SaveChanges();
                        break;
                    }
                case nameof(Events.ShoppingCard.AddToUser):
                    {
                        var m = JsonConvert.DeserializeObject<Events.ShoppingCard.AddToUser>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        var sh = db.Bill_ShoppingCards.FirstOrDefault(p => p.Id == m.Id);
                        if (sh == null) { _logger.LogError("Topic {Topic} Message {Ofsset} Id Not In Database", result.Topic, result.Offset); return; }
                        sh.WalletId = db.Bill_Wallets.First(p => p.UserId == m.UserId).Id;
                        sh.UserId = m.UserId;
                        db.Bill_ShoppingCards.Update(sh);
                        db.SaveChanges();
                        break;
                    }
                case nameof(Events.ShoppingCard.AddCourse):
                    {
                        var m = JsonConvert.DeserializeObject<Events.ShoppingCard.AddCourse>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        var sh = db.Bill_ShoppingCards.FirstOrDefault(p => p.Id == m.CardId);
                        if (sh == null) { _logger.LogError("Topic {Topic} Message {Ofsset} Id Not In Database", result.Topic, result.Offset); return; }
                        sh.Courses.Add(m.CourseId);
                        db.Bill_ShoppingCards.Update(sh);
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
