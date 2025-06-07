using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Micro.Methods
{
    public static class Env
    {
        extension(IConfiguration configuration)
        {
            public void ReplaceFrom(string From)
            {
                foreach (var item in configuration.AsEnumerable())
                {
                    if (item.Value is string && item.Value.Contains("{{From}}"))
                        configuration[item.Key] = item.Value.Replace("{{From}}", From);
                    configuration["From"] = From;
                }
            }
        }
    }
}
