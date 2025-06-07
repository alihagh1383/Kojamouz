using Micro.Methods.Class;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace Micro.Methods
{
    public static class Events
    {
        extension(IServiceCollection services)
        {
            public void AddEveentBus()
            {
                services.AddSingleton<KafkaProducerService>();
                services.AddSingleton<EventBus>();
                services.AddHostedService(p => p.GetService<EventBus>()!);
            }
            public void AddEventConsumers(params List<Type> Consumers)
            {
                foreach (var item in Consumers)
                    if (item.BaseType == typeof(BackgroundService))
                    {
                        services.AddSingleton(item);
                        services.AddHostedService(p => (BackgroundService)p.GetRequiredService(item));
                    }
            }
        }
    }
}
