namespace QRGenerator.Api.Models;

public class ItemQrResponse
{
    public string ItemCode { get; set; } = string.Empty;
    public string ItemUrl { get; set; } = string.Empty;         // QR’ın gösterdiği URL (sadece URL, JSON değil)
    public string QrImageBase64 { get; set; } = string.Empty;   // data:image/png;base64,...
}

