using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using MCP.Auth;
using Microsoft.Extensions.Configuration;
using MCP.Helpers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

builder.Services.AddHttpClient();

AppConfig.Init(builder.Configuration);

var app = builder.Build();

app.MapGet("/api/health", () => Results.Ok("Healthy"));

app.MapMcp();

app.Urls.Add(AppConfig.Get("MCPURLs:Local"));

app.Run();
