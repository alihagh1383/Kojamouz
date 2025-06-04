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
                            InstituteId = m.Institute,
                            buyable = true,
                            StudentsUserId = []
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
                        var Admin = bdb.Bill_Wallets.First(p => p.UserId == Global.AdminGuid);

                        var Buyer = bdb.Bill_Wallets.First(p => p.UserId == m.UserID);
                        var BuyerI = (Buyer.inviter != null) ? bdb.Bill_Wallets.First(p => p.UserId == Buyer.inviter) : null;
                        var BuyerII = (BuyerI?.inviter != null) ? bdb.Bill_Wallets.First(p => p.UserId == BuyerI.inviter) : null;

                        var Seler = bdb.Bill_Wallets.First(p => p.InstituteId == bc.InstituteId);
                        var SelerI = (Seler.inviter != null) ? bdb.Bill_Wallets.First(p => p.UserId == Seler.inviter) : null;
                        var SelerII = (SelerI?.inviter != null) ? bdb.Bill_Wallets.First(p => p.UserId == SelerI.inviter) : null;

                        var t = (new Data.Transition
                        {
                            Amount = m.Price * (decimal)0.60,
                            DateTime = DateTime.UtcNow,
                            For = $" User  {m.UserID} By {m.CourseId}",
                            IsOut = false,
                        });

                        Buyer?.Transitions.Add(new Data.Transition
                        {
                            Amount = m.Price,
                            DateTime = DateTime.UtcNow,
                            For = $"By {m.CourseId}",
                            IsOut = true,
                        });
                        Buyer?.Balance -= m.Price;

                        BuyerI?.Transitions.Add(new Data.Transition
                        {
                            Amount = m.Price * (decimal)0.15,
                            DateTime = DateTime.UtcNow,
                            For = $" User  {m.UserID} By {m.CourseId}",
                            IsOut = false,
                        });
                        BuyerI?.Balance += m.Price * (decimal)0.15;
                        if (BuyerI != null) t.For += $" SelerI {BuyerI.UserId}";
                        else t.Amount += m.Price * (decimal)0.15;

                        BuyerII?.Transitions.Add(new Data.Transition
                        {
                            Amount = m.Price * (decimal)0.05,
                            DateTime = DateTime.UtcNow,
                            For = $" User  {m.UserID} By {m.CourseId}",
                            IsOut = false,
                        });
                        BuyerII?.Balance += m.Price * (decimal)0.05;
                        if (BuyerII != null) t.For += $" BuyerII {BuyerII.UserId}";
                        else t.Amount += m.Price * (decimal)0.05;

                        SelerI?.Transitions.Add(new Data.Transition
                        {
                            Amount = m.Price * (decimal)0.10,
                            DateTime = DateTime.UtcNow,
                            For = $" User  {m.UserID} By {m.CourseId}",
                            IsOut = false,
                        });
                        SelerI?.Balance += m.Price * (decimal)0.10;
                        if (SelerI != null) t.For += $" SelerI {SelerI.UserId}";
                        else t.Amount += m.Price * (decimal)0.10;

                        SelerII?.Transitions.Add(new Data.Transition
                        {
                            Amount = m.Price * (decimal)0.05,
                            DateTime = DateTime.UtcNow,
                            For = $" User  {m.UserID} By {m.CourseId}",
                            IsOut = false,
                        });
                        SelerII?.Balance += m.Price * (decimal)0.05;
                        if (SelerII != null) t.For += $" SelerI {SelerII.UserId}";
                        else t.Amount += m.Price * (decimal)0.05;

                        bdb.Bill_Wallets.Update(Buyer!);
                        if (SelerI != null) bdb.Bill_Wallets.Update(SelerI);
                        if (SelerII != null) bdb.Bill_Wallets.Update(SelerII);
                        if (BuyerI != null) bdb.Bill_Wallets.Update(BuyerI);
                        if (BuyerII != null) bdb.Bill_Wallets.Update(BuyerII);

                        Admin.Balance += t.Amount;
                        bdb.Bill_Wallets.Update(Admin);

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
