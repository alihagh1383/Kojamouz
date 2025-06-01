using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Driver.Authentication;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mono.Share.Kafka
{
    public class KafkaProducerService
    {
        private readonly IProducer<string, string> _producer;
        private readonly ILogger<KafkaProducerService> _logger;

        public KafkaProducerService(IConfiguration configuration, ILogger<KafkaProducerService> logger)
        {
            _logger = logger;
            var producerconfig = new ProducerConfig
            {
                SecurityProtocol = SecurityProtocol.SaslPlaintext,
                SaslMechanism = SaslMechanism.Plain,
                BootstrapServers = configuration["Kafka:BootstrapServers"],
                SaslUsername = configuration["Kafka:Username"],
                SaslPassword = configuration["Kafka:Password"]
            };

            _producer = new ProducerBuilder<string, string>(producerconfig).Build();
        }

        public async Task ProduceAsync(string topic, string key, string message)
        {
            var kafkamessage = new Message<string, string> { Value = message, Key = key };

            var d = await _producer.ProduceAsync(topic, kafkamessage);
            if (d != null) _logger.LogInformation($"topic {topic} > offset {d.Offset}");
            else _logger.LogError($"push to topic {topic} faild");
        }
    }
}
