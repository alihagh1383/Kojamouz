using System;
using System.Collections.Generic;
using System.Text;

namespace Mono.Share.Methods
{
    public static class EnvFile
    {
        public static void Load(string From)
        {
            var s = "*.env";
            foreach (var filePath in Directory.GetFiles(AppContext.BaseDirectory, s, SearchOption.TopDirectoryOnly))
                if (File.Exists(filePath))
                    foreach (var line in File.ReadAllLines(filePath))
                    {
                        if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
                        var parts = line.Split('=', 2);
                        if (parts.Length != 2) continue;
                        var key = parts[0].Trim();
                        var value = parts[1].Trim();
                        value = value.Replace("{{From}}", From);
                        Environment.SetEnvironmentVariable(key, value);
                    }
        }
    }
}
