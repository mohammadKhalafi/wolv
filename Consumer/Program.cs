using Consumer;
using Microsoft.Extensions.Hosting;
using Wolverine;
using Wolverine.Redis;

var builder = Host.CreateApplicationBuilder();

builder.UseWolverine(opts =>
{
    opts.Discovery.IncludeType<MessageHandler>();
    opts.UseRedisTransport("localhost:6379").AutoProvision();
    opts.ListenToRedisStream("demo.messages", "group1");
}); 

using var host = builder.Build();
await host.RunAsync();