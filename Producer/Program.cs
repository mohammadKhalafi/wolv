using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Producer;
using Wolverine;
using Wolverine.Redis;

var builder = Host.CreateApplicationBuilder();

builder.UseWolverine(opts =>
{
    opts.UseRedisTransport("localhost:6379").AutoProvision();
    opts.PublishAllMessages().ToRedisStream("demo.messages");
});

using var host = builder.Build();
await host.StartAsync();

var bus = host.Services.GetRequiredService<IMessageBus>();

while (true)
{
    var inputMessage = Console.ReadLine();
    var report = await bus.InvokeAsync<Report>(new Event1 { Message = inputMessage });
    Console.WriteLine(report.Message);
}


await host.StopAsync();