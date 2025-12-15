namespace QRGenerator.Api.Models;

public class QrGenerateResponse
{
    public string PayloadJson { get; set; } = string.Empty;
    public string ImageBase64 { get; set; } = string.Empty;
}

