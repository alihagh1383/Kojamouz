using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mono.Share.Kafka
{
    internal class KafkaConsumerService : BackgroundService
    {
        private readonly IConsumer<string, string> _consumer;
        private readonly ILogger _logger;
        private readonly EventBus _eventBus;
        private readonly List<Type> _eventTypes = [];

        public KafkaConsumerService(
            IConfiguration configuration,
            ILogger logger,
            EventBus eventBus)
        {
            _logger = logger;
            _eventBus = eventBus;
            var consumerConfig = new ConsumerConfig
            {
                GroupId = configuration["Kafka:Gid"],
                AutoOffsetReset = AutoOffsetReset.Earliest,
                SecurityProtocol = SecurityProtocol.SaslPlaintext,
                SaslMechanism = SaslMechanism.Plain,
                BootstrapServers = configuration["Kafka:BootstrapServers"],
                SaslUsername = configuration["Kafka:Username"],
                SaslPassword = configuration["Kafka:Password"]
            };
            _consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        }
        public void addEventType(Type type)
        {
            _eventTypes.Add(type);
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var tik = TimeSpan.FromTicks(1);
            Console.WriteLine(string.Join(",", _eventTypes.Select(p => p.Name)));
            _consumer.Subscribe(_eventTypes.Select(p => p.Name));
            while (!stoppingToken.IsCancellationRequested)
            {
                await ProcessKafkaMessage(stoppingToken);
            }
            _consumer.Close();
        }

        public async Task ProcessKafkaMessage(CancellationToken stoppingToken)
        {
            //try
            //{
            //    var consumeResult = _consumer.Consume(stoppingToken);
            //    if (_eventTypes.FirstOrDefault(p => p.Name == consumeResult.Topic) is { } t)
            //    {
            //        Console.WriteLine(consumeResult.Message.Value);
            //        if (JsonConvert.DeserializeObject(consumeResult.Message.Value, t) is Event Ev) _eventBus.AddEventFromConsume(Ev);
            //    }
            //    else _logger.LogError("Topic {Topic} Not Valid", consumeResult.Topic);
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError($"Error processing Kafka message: {ex.Message}");
            //}
            await Task.CompletedTask;
        }

    }
}
