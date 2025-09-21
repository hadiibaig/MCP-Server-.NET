using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace MCP.Extensions
{
    /// <summary>
    /// Provides extension methods for <see cref="IEndpointRouteBuilder"/> to add MCP endpoints.
    /// </summary>
    public static class McpEndpointRouteBuilderExtensions
    {
        /// <summary>
        /// Sets up endpoints for handling MCP Streamable HTTP transport.
        /// This version uses reflection to work with internal classes.
        /// </summary>
        /// <param name="endpoints">The web application to attach MCP HTTP endpoints.</param>
        /// <param name="pattern">The route pattern prefix to map to.</param>
        /// <returns>Returns a builder for configuring additional endpoint conventions like authorization policies.</returns>
        public static IEndpointConventionBuilder MapMcp(this IEndpointRouteBuilder endpoints, [StringSyntax("Route")] string pattern = "")
        {
            var serviceProvider = endpoints.ServiceProvider;

            // Get the assembly containing the MCP types
            var mcpAssembly = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name == "ModelContextProtocol.AspNetCore");

            if (mcpAssembly == null)
            {
                throw new InvalidOperationException("ModelContextProtocol.AspNetCore assembly not found. Make sure the package is installed.");
            }

            // Get the internal types using reflection
            var streamableHttpHandlerType = mcpAssembly.GetType("ModelContextProtocol.AspNetCore.StreamableHttpHandler");
            var sseHandlerType = mcpAssembly.GetType("ModelContextProtocol.AspNetCore.SseHandler");
            var httpServerTransportOptionsType = mcpAssembly.GetType("ModelContextProtocol.AspNetCore.HttpServerTransportOptions");

            if (streamableHttpHandlerType == null)
            {
                throw new InvalidOperationException("StreamableHttpHandler type not found. The MCP library structure may have changed.");
            }

            // Try to get the handler from DI container
            var streamableHttpHandler = serviceProvider.GetService(streamableHttpHandlerType);

            if (streamableHttpHandler == null)
            {
                throw new InvalidOperationException("You must call WithHttpTransport(). Unable to find required services. Call builder.Services.AddMcpServer().WithHttpTransport() in application startup code.");
            }

            var mcpGroup = endpoints.MapGroup(pattern);
            var streamableHttpGroup = mcpGroup.MapGroup("")
                .WithDisplayName(b => $"MCP Streamable HTTP | {b.DisplayName}");

            // Get the methods using reflection
            var handlePostMethod = streamableHttpHandlerType.GetMethod("HandlePostRequestAsync");
            var handleGetMethod = streamableHttpHandlerType.GetMethod("HandleGetRequestAsync");
            var handleDeleteMethod = streamableHttpHandlerType.GetMethod("HandleDeleteRequestAsync");

            if (handlePostMethod != null)
            {
                streamableHttpGroup.MapPost("", async (HttpContext context) =>
                {
                    var task = (Task)handlePostMethod.Invoke(streamableHttpHandler, new object[] { context })!;
                    await task;
                })
                .WithMetadata(new AcceptsMetadata(["application/json"]))
                .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status200OK, contentTypes: ["text/event-stream"]))
                .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status202Accepted));
            }

            // Check if we have transport options to determine if we're in stateless mode
            bool isStateless = false;

            if (httpServerTransportOptionsType != null)
            {
                var httpServerTransportOptions = serviceProvider.GetService(httpServerTransportOptionsType);
                if (httpServerTransportOptions != null)
                {
                    var statelessProperty = httpServerTransportOptionsType.GetProperty("Stateless");
                    if (statelessProperty != null)
                    {
                        isStateless = (bool)statelessProperty.GetValue(httpServerTransportOptions)!;
                    }
                }
            }

            if (!isStateless)
            {
                if (handleGetMethod != null)
                {
                    streamableHttpGroup.MapGet("", async (HttpContext context) =>
                    {
                        var task = (Task)handleGetMethod.Invoke(streamableHttpHandler, new object[] { context })!;
                        await task;
                    })
                    .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status200OK, contentTypes: ["text/event-stream"]));
                }

                if (handleDeleteMethod != null)
                {
                    streamableHttpGroup.MapDelete("", async (HttpContext context) =>
                    {
                        var task = (Task)handleDeleteMethod.Invoke(streamableHttpHandler, new object[] { context })!;
                        await task;
                    });
                }

                // Map legacy HTTP with SSE endpoints
                if (sseHandlerType != null)
                {
                    var sseHandler = serviceProvider.GetService(sseHandlerType);

                    if (sseHandler != null)
                    {
                        var sseGroup = mcpGroup.MapGroup("")
                            .WithDisplayName(b => $"MCP HTTP with SSE | {b.DisplayName}");

                        var handleSseMethod = sseHandlerType.GetMethod("HandleSseRequestAsync");
                        var handleMessageMethod = sseHandlerType.GetMethod("HandleMessageRequestAsync");

                        if (handleSseMethod != null)
                        {
                            sseGroup.MapGet("/sse", async (HttpContext context) =>
                            {
                                var task = (Task)handleSseMethod.Invoke(sseHandler, new object[] { context })!;
                                await task;
                            })
                            .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status200OK, contentTypes: ["text/event-stream"]));
                        }

                        if (handleMessageMethod != null)
                        {
                            sseGroup.MapPost("/message", async (HttpContext context) =>
                            {
                                var task = (Task)handleMessageMethod.Invoke(sseHandler, new object[] { context })!;
                                await task;
                            })
                            .WithMetadata(new AcceptsMetadata(["application/json"]))
                            .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status202Accepted));
                        }
                    }
                }
            }

            return mcpGroup;
        }
    }
}