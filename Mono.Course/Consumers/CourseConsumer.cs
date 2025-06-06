using Confluent.Kafka;
using Mono.Course.Data.Db;
using Mono.Share.Kafka;
using Newtonsoft.Json;

namespace Mono.Institute.Consumers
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
            var idb = _services.CreateScope().ServiceProvider.GetService<CourseDbContext>()!;
            switch (result.Message.Key)
            {
                case nameof(Events.Course.Add):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Course.Add>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        idb.Course_Courses.Add(new Course.Data.CourseModel()
                        {
                            Id = m.Id,
                            Accessories = m.Accessories,
                            Address = m.Address,
                            Capacity = m.Capacity,
                            CategoryId = m.Category,
                            CertificateType = m.CertificateType,
                            Description = m.Description,
                            Discount = m.Discount,
                            EndDate = m.EndDate,
                            HasDormitory = m.HasDormitory,
                            ImageIds = m.Images,
                            InstituteId = m.Institute,
                            Level = m.Level,
                            LocationRangeId = m.LocationRange,
                            MinCapacity = m.MinCapacity,
                            Price = m.Price,
                            Name = m.Name,
                            Requirements = m.Requirements,
                            StartDate = m.StartDate,
                            Times = m.Times,
                            ProfessorId = m.Professors,
                        });
                        idb.SaveChanges();
                        break;
                    }
                case nameof(Events.Course.Edit):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Course.Edit>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        var Ic = idb.Course_Courses.FirstOrDefault(p => p.Id == m.Id);
                        if (Ic != null)
                        {
                            Ic.Id = m.Id;
                            Ic.Accessories = m.Accessories;
                            Ic.Address = m.Address;
                            Ic.Capacity = m.Capacity;
                            Ic.CategoryId = m.Category;
                            Ic.CertificateType = m.CertificateType;
                            Ic.Description = m.Description;
                            Ic.Discount = m.Discount;
                            Ic.EndDate = m.EndDate;
                            Ic.HasDormitory = m.HasDormitory;
                            Ic.ImageIds = m.Images;
                            Ic.InstituteId = m.Institute;
                            Ic.Level = m.Level;
                            Ic.LocationRangeId = m.LocationRange;
                            Ic.MinCapacity = m.MinCapacity;
                            Ic.Price = m.Price;
                            Ic.Name = m.Name;
                            Ic.Requirements = m.Requirements;
                            Ic.StartDate = m.StartDate;
                            Ic.Times = m.Times;
                            Ic.ProfessorId = m.Professors;
                            idb.Course_Courses.Update(Ic);
                            idb.SaveChanges();
                        }
                        else _logger.LogError("Topic {Topic} Message {Offset} Course Not Found For Update", result.Topic, result.Offset);
                        break;
                    }
                case nameof(Events.Course.PreBuy):
                    {
                        var m = JsonConvert.DeserializeObject<Events.Course.PreBuy>(result.Message.Value);
                        if (m == null) { _logger.LogError("Topic {Topic} Message Not Valid", result.Topic); return; }
                        var Ic = idb.Course_Courses.First(p => p.Id == m.CourseId);
                        Ic.StudentsUserId.Add(m.UserID);
                        if (Ic.StudentsUserId.Count > Ic.Capacity) { Ic.Full = true; }
                        idb.Course_Courses.Update(Ic);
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
