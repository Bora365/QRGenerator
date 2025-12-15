using Microsoft.AspNetCore.Mvc;
using QRGenerator.Api.Models;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;
using System.Text.Json;
using ZXing;
using ZXing.Common;

namespace QRGenerator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[SupportedOSPlatform("windows")]
public class QrCodeController : ControllerBase
{
    private readonly JsonSerializerOptions _jsonOptions;

    public QrCodeController()
    {
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };
    }

    /// <summary>
    /// QR kod üretir. İstekteki bilgileri JSON formatına çevirip QR kod görseli oluşturur.
    /// </summary>
    /// <param name="request">QR kod içeriği için gerekli bilgiler</param>
    /// <returns>QR kod görseli (Base64 formatında) ve JSON payload</returns>
    [HttpPost("generate")]
    [ProducesResponseType(typeof(QrGenerateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Generate([FromBody] QrGenerateRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Url))
        {
            return BadRequest(new { message = "URL alanı boş olamaz." });
        }

        var payload = new QrDataPayload
        {
            Test = request.Test,
            Url = request.Url,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Company = request.Company,
            Operation = request.Operation
        };

        var payloadJson = JsonSerializer.Serialize(payload, _jsonOptions);

        using var qrGenerator = new QRCodeGenerator();
        var qrCodeData = qrGenerator.CreateQrCode(payloadJson, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrCodeData);
        var qrCodeBytes = qrCode.GetGraphic(20);

        var imageBase64 = Convert.ToBase64String(qrCodeBytes);
        var imageBase64WithPrefix = $"data:image/png;base64,{imageBase64}";

        var response = new QrGenerateResponse
        {
            PayloadJson = payloadJson,
            ImageBase64 = imageBase64WithPrefix
        };

        return Ok(response);
    }

    /// <summary>
    /// QR kod görselini decode eder ve içeriğini okur.
    /// </summary>
    /// <param name="request">Base64 formatında QR kod görseli</param>
    /// <returns>QR kod içeriği ve deserialize edilmiş payload (eğer geçerli JSON ise)</returns>
    [HttpPost("decode")]
    [ProducesResponseType(typeof(QrDecodeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Decode([FromBody] QrDecodeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ImageBase64))
        {
            return BadRequest(new { message = "ImageBase64 alanı boş olamaz." });
        }

        try
        {
            var base64String = request.ImageBase64;
            
            if (base64String.StartsWith("data:image/png;base64,", StringComparison.OrdinalIgnoreCase))
            {
                base64String = base64String.Substring("data:image/png;base64,".Length);
            }

            var imageBytes = Convert.FromBase64String(base64String);
            
            using var ms = new MemoryStream(imageBytes);
            using var bitmap = new Bitmap(ms);

            var rgbBytes = GetRgbBytes(bitmap);
            var luminanceSource = new RGBLuminanceSource(rgbBytes, bitmap.Width, bitmap.Height);

            var reader = new BarcodeReaderGeneric
            {
                AutoRotate = true,
                Options = new DecodingOptions
                {
                    TryInverted = true
                }
            };
            
            var result = reader.Decode(luminanceSource);

            if (result == null || string.IsNullOrWhiteSpace(result.Text))
            {
                return BadRequest(new { message = "QR kod okunamadı veya geçersiz görsel formatı." });
            }

            var rawText = result.Text;
            QrDataPayload? payload = null;

            try
            {
                payload = JsonSerializer.Deserialize<QrDataPayload>(rawText, _jsonOptions);
            }
            catch
            {
            }

            var response = new QrDecodeResponse
            {
                RawText = rawText,
                Payload = payload
            };

            return Ok(response);
        }
        catch (System.FormatException)
        {
            return BadRequest(new { message = "Geçersiz Base64 formatı." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"QR kod işlenirken hata oluştu: {ex.Message}" });
        }
    }

    [SupportedOSPlatform("windows")]
    private static byte[] GetRgbBytes(Bitmap bitmap)
    {
        var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
        var bitmapData = bitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        
        try
        {
            var bytes = new byte[bitmapData.Stride * bitmapData.Height];
            System.Runtime.InteropServices.Marshal.Copy(bitmapData.Scan0, bytes, 0, bytes.Length);
            
            var rgbBytes = new byte[bitmap.Width * bitmap.Height * 3];
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    var sourceIndex = y * bitmapData.Stride + x * 3;
                    var targetIndex = (y * bitmap.Width + x) * 3;
                    rgbBytes[targetIndex] = bytes[sourceIndex + 2];     // R
                    rgbBytes[targetIndex + 1] = bytes[sourceIndex + 1]; // G
                    rgbBytes[targetIndex + 2] = bytes[sourceIndex];     // B
                }
            }
            
            return rgbBytes;
        }
        finally
        {
            bitmap.UnlockBits(bitmapData);
        }
    }
}

