using Wolverine.Attributes;

namespace Consumer;

[MessageIdentity("report1")]
public class Report
{
    public string Message { get; set; }
}