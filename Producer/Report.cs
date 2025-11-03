using Wolverine.Attributes;

namespace Producer;

[MessageIdentity("report1")]
public class Report
{
    public string Message { get; set; }
}