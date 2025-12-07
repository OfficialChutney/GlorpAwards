using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF
{
    public static class ConfigBuilder
    {
        public static IConfigurationRoot Build()
        {
            return new ConfigurationBuilder()
                .AddUserSecrets(typeof(ConfigBuilder).Assembly)
                .AddEnvironmentVariables()
                .Build();
        }
    }
}
