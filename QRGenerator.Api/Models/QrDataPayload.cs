namespace QRGenerator.Api.Models;

public class QrDataPayload
{
    public string Test { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public QrOperationType Operation { get; set; }
}

