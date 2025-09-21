using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCP.Helpers
{
    public static class AppConfig
    {
        public static IConfiguration Configuration { get; private set; }

        public static void Init(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public static string Get(string key)
        {
            return Configuration[key] ?? "";
        }
    }
}
