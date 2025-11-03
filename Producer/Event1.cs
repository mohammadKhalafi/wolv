using Wolverine.Attributes;

namespace Producer;

[MessageIdentity("event1")]
public class Event1
{
    public string Message { get; set; }
}