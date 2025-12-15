namespace QRGenerator.Api.Models;

public class QrDecodeResponse
{
    public string RawText { get; set; } = string.Empty;
    public QrDataPayload? Payload { get; set; }
}

