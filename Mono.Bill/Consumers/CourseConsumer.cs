using Confluent.Kafka;
using Mono.Bill.Data.Db;
using Mono.Share.Kafka;
using Newtonsoft.Json;

namespace Mono.Bill.Consumers
{
    public class CourseConsumer : BackgroundService
    {
        private readonly IConsumer<string, string> _consumer;
        private readonly ILogger<CourseConsumer> _logger;
        private readonly EventBus _eventBus;
        private readonly IServiceProvider _services;
        public CourseConsumer(IConfiguration configuration, ILogger<CourseConsumer> logger, EventBus eventBus, IServiceProvider services)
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
            _consumer.Subscribe(nameof(Events.Course));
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
            var bdb = _services.CreateScope().ServiceProvider.GetService<BillDbContext>()!;
            switch (result.Message.Key)
            {
                case nameof(Events.Course.Add):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Course.Add>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        bdb.Bill_Courses.Add(new Data.CourseModel
                        {
                            Id = m.Id,
                            Price = m.Price,
                            Capacity = m.Capacity,
                        });
                        bdb.SaveChanges();
                        break;
                    }
                case nameof(Events.Course.Edit):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Course.Edit>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        var bc = bdb.Bill_Courses.FirstOrDefault(p => p.Id == m.Id);
                        if (bc != null)
                        {
                            bc.Price = m.Price;
                            bc.Capacity = m.Capacity;
                            bdb.Bill_Courses.Update(bc);
                            bdb.SaveChanges();
                        }

                        break;
                    }
                case nameof(Events.Course.PreBuy):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Course.PreBuy>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        var bc = bdb.Bill_Courses.First(p => p.Id == m.CourseId);
                        bc.StudentsUserId.Add(m.UserID);
                        var bw = bdb.Bill_Wallets.First(p => p.UserId == m.UserID);
                        bw.Transitions.Add(new Data.Transition
                        {
                            Amount = m.Price,
                            For = m.CourseId.ToString(),
                            IsOut = true,
                            Description = "Buy " + m.CourseId.ToString(),
                        });
                        bw.Balance -= m.Price;
                        if (bc.StudentsUserId.Count > bc.Capacity) { bc.buyable = true; }
                        bdb.Bill_Courses.Update(bc);
                        bdb.Bill_Wallets.Update(bw);
                        bdb.SaveChanges();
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
