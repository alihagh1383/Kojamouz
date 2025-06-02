using Confluent.Kafka;
using Mono.Controllers.Institute.V1;
using Mono.Data.Auth.Db;
using Mono.Data.Institute.Db;
using Mono.Data.Web.Db;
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
            var wdb = _services.CreateScope().ServiceProvider.GetService<WebDbContext>()!;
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
                        wdb.Web_Courses.Add(new Data.Web.CourseModel() { Id = m.Id });
                        break;
                    }
                case nameof(Events.Course.Edit):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Course.Edit>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        var c = idb.Institute_Courses.FirstOrDefault(p => p.Id == m.Id);
                        if (c == null) { _logger.LogError("Topic {Topic} Message {Offset} Course Not Found For Update", result.Topic, result.Offset); return; }
                        c.Id = m.Id;
                        c.Accessories = m.Accessories;
                        c.Address = m.Address;
                        c.Capacity = m.Capacity;
                        c.Category = m.Category;
                        c.CertificateType = m.CertificateType;
                        c.Description = m.Description;
                        c.Discount = m.Discount;
                        c.EndDate = m.EndDate;
                        c.HasDormitory = m.HasDormitory;
                        c.Images = m.Images;
                        c.Institute = m.Institute;
                        c.Level = m.Level;
                        c.LocationRange = m.LocationRange;
                        c.MinCapacity = m.MinCapacity;
                        c.Price = m.Price;
                        c.Name = m.Name;
                        c.Requirements = m.Requirements;
                        c.StartDate = m.StartDate;
                        c.Times = m.Times;
                        c.Professor = m.Professors;
                        idb.Institute_Courses.Update(c);
                        idb.SaveChanges();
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
