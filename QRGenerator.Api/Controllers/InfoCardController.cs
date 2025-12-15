using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace QRGenerator.Api.Controllers;

[ApiController]
[Route("cards")]
[ApiExplorerSettings(IgnoreApi = true)] // Swagger'da görünmesin, sadece QR yönlendirmesi için
public class InfoCardController : ControllerBase
{
    // GET /cards/car/toyota-corolla
    [HttpGet("car/toyota-corolla")]
    public IActionResult ToyotaCorolla()
    {
        var rows = new (string Label, string Value)[]
        {
            ("Marka/Model", "Toyota Corolla 1.6"),
            ("Plaka", "34 ABC 123"),
            ("Model Yılı", "2021"),
            ("Renk", "Beyaz"),
            ("Şasi No", "JTDBR32E4M1234567"),
            ("Motor Hacmi", "1598 cc"),
            ("Yakıt", "Benzin"),
            ("Kullanım Tipi", "Havuz Araç"),
            ("Envanter No", "ARAC-2021-0001")
        };

        return RenderCard(
            title: "Toyota Corolla Bilgi Kartı",
            subtitle: "Araç Detayları",
            headerClass: "bg-primary",
            rows: rows
        );
    }

    // GET /cards/car/fiat-egea
    [HttpGet("car/fiat-egea")]
    public IActionResult FiatEgea()
    {
        var rows = new (string Label, string Value)[]
        {
            ("Marka/Model", "Fiat Egea 1.3 Multijet"),
            ("Plaka", "34 XYZ 456"),
            ("Model Yılı", "2020"),
            ("Renk", "Gri"),
            ("Yakıt", "Dizel"),
            ("Kullanım Tipi", "Saha Satış"),
            ("Envanter No", "ARAC-2020-0008")
        };

        return RenderCard(
            title: "Fiat Egea Bilgi Kartı",
            subtitle: "Araç Detayları",
            headerClass: "bg-primary",
            rows: rows
        );
    }

    // GET /cards/pc/dell-latitude
    [HttpGet("pc/dell-latitude")]
    public IActionResult DellLatitude()
    {
        var rows = new (string Label, string Value)[]
        {
            ("Marka/Model", "Dell Latitude 5420"),
            ("Seri No", "DL-5420-2022-0015"),
            ("İşlemci", "Intel i7-1165G7"),
            ("RAM", "16 GB DDR4"),
            ("Disk", "512 GB NVMe SSD"),
            ("Ekran", "14\" FHD"),
            ("OS", "Windows 11 Pro"),
            ("Envanter No", "PC-2022-0015"),
            ("Kullanıcı", "Bora Yılmaz")
        };

        return RenderCard(
            title: "Dell Latitude 5420 Bilgisayar Kartı",
            subtitle: "Bilgisayar Detayları",
            headerClass: "bg-success",
            rows: rows
        );
    }

    // GET /cards/pc/hp-probook
    [HttpGet("pc/hp-probook")]
    public IActionResult HpProbook()
    {
        var rows = new (string Label, string Value)[]
        {
            ("Marka/Model", "HP ProBook 450 G8"),
            ("Seri No", "HP-450G8-2021-0009"),
            ("İşlemci", "Intel i5-1135G7"),
            ("RAM", "8 GB DDR4"),
            ("Disk", "256 GB NVMe SSD"),
            ("OS", "Windows 10 Pro"),
            ("Envanter No", "PC-2021-0009"),
            ("Kullanıcı", "Satış Ekibi")
        };

        return RenderCard(
            title: "HP ProBook 450 G8 Bilgisayar Kartı",
            subtitle: "Bilgisayar Detayları",
            headerClass: "bg-success",
            rows: rows
        );
    }

    private ContentResult RenderCard(string title, string subtitle, string headerClass, (string Label, string Value)[] rows)
    {
        var sb = new StringBuilder();

        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"tr\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"utf-8\" />");
        sb.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />");
        sb.AppendLine("  <title>Bilgi Kartı</title>");
        sb.AppendLine("  <link href=\"https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css\" rel=\"stylesheet\">");
        sb.AppendLine("  <style>");
        sb.AppendLine("    body { background-color: #f8f9fa; }");
        sb.AppendLine("    .info-card { max-width: 720px; margin: 40px auto; }");
        sb.AppendLine("    .info-card .card { border: none; box-shadow: 0 6px 24px rgba(0,0,0,0.12); }");
        sb.AppendLine("    .info-card .card-header { color: #fff; }");
        sb.AppendLine("    dl { margin: 0; }");
        sb.AppendLine("    dt { font-weight: 600; color: #6c757d; }");
        sb.AppendLine("    dd { margin-bottom: 1rem; font-size: 1.05rem; }");
        sb.AppendLine("  </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body class=\"bg-light\">");
        sb.AppendLine("  <div class=\"info-card px-3\">");
        sb.AppendLine("    <div class=\"card shadow-sm\">");
        sb.AppendLine($"      <div class=\"card-header {headerClass}\">");
        sb.AppendLine($"        <h4 class=\"mb-0\">{title}</h4>");
        sb.AppendLine($"        <small class=\"opacity-75\">{subtitle}</small>");
        sb.AppendLine("      </div>");
        sb.AppendLine("      <div class=\"card-body\">");
        sb.AppendLine("        <dl class=\"row\">");

        foreach (var row in rows)
        {
            sb.AppendLine("          <dt class=\"col-sm-4\">" + row.Label + "</dt>");
            sb.AppendLine("          <dd class=\"col-sm-8\">" + row.Value + "</dd>");
        }

        sb.AppendLine("        </dl>");
        sb.AppendLine("        <div class=\"text-muted mt-3\" style=\"font-size: 0.9rem;\">");
        sb.AppendLine("          Bu ekran sadece bilgi amaçlıdır. QR kod burada tekrar gösterilmez.");
        sb.AppendLine("        </div>");
        sb.AppendLine("      </div>");
        sb.AppendLine("    </div>");
        sb.AppendLine("  </div>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");

        return Content(sb.ToString(), "text/html; charset=utf-8");
    }
}

