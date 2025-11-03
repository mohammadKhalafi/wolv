using Wolverine.Attributes;

namespace Consumer;

[MessageIdentity("event1")]
public class Event1
{
    public string Message { get; set; }
}