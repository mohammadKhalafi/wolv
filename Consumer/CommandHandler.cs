using Wolverine.Attributes;

namespace Consumer;

[WolverineHandler]
public class MessageHandler
{
    public Task<Report> HandleAsync(Event1 message)
    {
        Console.WriteLine("HandleAsync");
        Console.WriteLine(message.Message);
        return Task.FromResult(new Report
        {
            Message = "report message" + message.Message
        });
    } 
}