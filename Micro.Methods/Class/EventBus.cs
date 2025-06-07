using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MrX.Web.Extension;
using System.Threading.Channels;
using Micro.Share;

namespace Micro.Methods.Class
{
    public class EventBus : BackgroundService
    {
        private readonly Channel<Micro.Share.Event> EventsForProduce = Channel.CreateUnbounded<Micro.Share.Event>(new());
        private readonly KafkaProducerService _kafkaProducerService;
        private readonly ILogger<EventBus> _logger;
        public EventBus(ILogger<EventBus> logger, KafkaProducerService producerService, IConfiguration configuration)
        {
            _kafkaProducerService = producerService;
            _logger = logger;
        }
        public void AddEvent(Micro.Share.Event Event)
        {
            while (!EventsForProduce.Writer.TryWrite(Event)) ;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Timed Hosted Service running.");
            while (true)
            {

                try
                {
                    while (await EventsForProduce.Reader.WaitToReadAsync(stoppingToken))
                        if (EventsForProduce.Reader.TryRead(out Micro.Share.Event? Event))
                            if (Event is { }) _ = _kafkaProducerService.ProduceAsync(Event.For, Event.Key, Event.ToJson());
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Events Bus Error");
                }
            }
        }
    }
}