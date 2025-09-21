using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCP.Tools
{
    [McpServerToolType]
    public static class EchoTool
    {
        [McpServerTool , Description("Echoes the message back to the client.")]
        public static string EchoMessage(string message) => $"hello from {message}";
    }
}
