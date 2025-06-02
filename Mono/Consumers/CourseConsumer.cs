using Confluent.Kafka;
using Mono.Controllers.Institute.V1;
using Mono.Data.Auth.Db;
using Mono.Data.Bill.Db;
using Mono.Data.Institute.Db;
using Mono.External;
using Mono.Share.Kafka;
using Mono.Share.Types;
using Newtonsoft.Json;
using System.Net;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Mono.Consumers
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
            var idb = _services.CreateScope().ServiceProvider.GetService<InstituteDbContext>()!;
            var bdb = _services.CreateScope().ServiceProvider.GetService<BillDbContext>()!;
            switch (result.Message.Key)
            {
                case nameof(Events.Course.Add):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Course.Add>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        idb.Institute_Courses.Add(new Data.Institute.CourseModel()
                        {
                            Id = m.Id,
                            Accessories = m.Accessories,
                            Address = m.Address,
                            Capacity = m.Capacity,
                            Category = m.Category,
                            CertificateType = m.CertificateType,
                            Description = m.Description,
                            Discount = m.Discount,
                            EndDate = m.EndDate,
                            HasDormitory = m.HasDormitory,
                            Images = m.Images,
                            Institute = m.Institute,
                            Level = m.Level,
                            LocationRange = m.LocationRange,
                            MinCapacity = m.MinCapacity,
                            Price = m.Price,
                            Name = m.Name,
                            Requirements = m.Requirements,
                            StartDate = m.StartDate,
                            Times = m.Times,
                            Professor = m.Professors,
                        });
                        bdb.Bill_Courses.Add(new Data.Bill.CourseModel
                        {
                            Id = m.Id,
                            Price = m.Price,
                            Capacity = m.Capacity,
                        });
                        idb.SaveChanges();
                        bdb.SaveChanges();
                        break;
                    }
                case nameof(Events.Course.Edit):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Course.Edit>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        var Ic = idb.Institute_Courses.FirstOrDefault(p => p.Id == m.Id);
                        if (Ic != null)
                        {
                            Ic.Id = m.Id;
                            Ic.Accessories = m.Accessories;
                            Ic.Address = m.Address;
                            Ic.Capacity = m.Capacity;
                            Ic.Category = m.Category;
                            Ic.CertificateType = m.CertificateType;
                            Ic.Description = m.Description;
                            Ic.Discount = m.Discount;
                            Ic.EndDate = m.EndDate;
                            Ic.HasDormitory = m.HasDormitory;
                            Ic.Images = m.Images;
                            Ic.Institute = m.Institute;
                            Ic.Level = m.Level;
                            Ic.LocationRange = m.LocationRange;
                            Ic.MinCapacity = m.MinCapacity;
                            Ic.Price = m.Price;
                            Ic.Name = m.Name;
                            Ic.Requirements = m.Requirements;
                            Ic.StartDate = m.StartDate;
                            Ic.Times = m.Times;
                            Ic.Professor = m.Professors;
                            idb.Institute_Courses.Update(Ic);
                            idb.SaveChanges();
                        }
                        else _logger.LogError("Topic {Topic} Message {Offset} Course Not Found For Update", result.Topic, result.Offset);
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
                        var Ic = idb.Institute_Courses.First(p => p.Id == m.CourseId);
                        Ic.StudentsUserId.Add(m.UserID);
                        if (Ic.StudentsUserId.Count > Ic.Capacity) { Ic.Full = true; }
                        idb.Institute_Courses.Update(Ic);
                        idb.SaveChanges();

                        var bc = bdb.Bill_Courses.First(p => p.Id == m.CourseId);
                        bc.StudentsUserId.Add(m.UserID);
                        var bw = bdb.Bill_Wallets.First(p => p.UserId == m.UserID);
                        bw.Transitions.Add(new Data.Bill.Transition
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
