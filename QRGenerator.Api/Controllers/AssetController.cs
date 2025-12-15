using Microsoft.AspNetCore.Mvc;
using QRGenerator.Api.Models;
using QRGenerator.Api.Services;
using QRCoder;
using System.Runtime.Versioning;
using System.Text.Json;

namespace QRGenerator.Api.Controllers;

[SupportedOSPlatform("windows")]
public class AssetController : Controller
{
    private readonly IAssetRepository _repository;
    private readonly IConfiguration _configuration;
    private readonly JsonSerializerOptions _jsonOptions;

    public AssetController(IAssetRepository repository, IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };
    }

    // GET: Asset
    public async Task<IActionResult> Index()
    {
        var assets = await _repository.GetAllAsync();
        
        // Her varlık için QR kod üret
        var baseUrl = _configuration["BaseUrl"] ?? $"{Request.Scheme}://{Request.Host}";
        var assetQrCodes = new Dictionary<int, string>();
        
        foreach (var asset in assets)
        {
            var qrUrl = $"{baseUrl.TrimEnd('/')}/Asset/Details/{asset.Id}";
            assetQrCodes[asset.Id] = GenerateQrCode(qrUrl);
        }
        
        ViewBag.AssetQrCodes = assetQrCodes;
        ViewBag.BaseUrl = baseUrl;
        
        return View(assets);
    }

    // GET: Asset/Create
    public IActionResult Create()
    {
        ViewBag.AssetTypes = new[]
        {
            new { Value = "IT", Label = "💻 IT Ekipmanı", Icon = "laptop" },
            new { Value = "Vehicle", Label = "🚗 Araç", Icon = "car-front" },
            new { Value = "Mobile", Label = "📱 Mobil Cihaz", Icon = "phone" },
            new { Value = "Facility", Label = "🦺 Tesis", Icon = "building" }
        };
        return View();
    }

    // POST: Asset/CreateIT
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateIT([FromForm] ITAsset model)
    {
        if (ModelState.IsValid)
        {
            var asset = await _repository.CreateAsync(model);
            return RedirectToAction(nameof(Details), new { id = asset.Id });
        }
        return View("Create", model);
    }

    // POST: Asset/CreateVehicle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateVehicle([FromForm] VehicleAsset model)
    {
        if (ModelState.IsValid)
        {
            var asset = await _repository.CreateAsync(model);
            return RedirectToAction(nameof(Details), new { id = asset.Id });
        }
        return View("Create", model);
    }

    // POST: Asset/CreateMobile
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMobile([FromForm] MobileAsset model)
    {
        if (ModelState.IsValid)
        {
            var asset = await _repository.CreateAsync(model);
            return RedirectToAction(nameof(Details), new { id = asset.Id });
        }
        return View("Create", model);
    }

    // POST: Asset/CreateFacility
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFacility([FromForm] FacilityAsset model)
    {
        if (ModelState.IsValid)
        {
            var asset = await _repository.CreateAsync(model);
            return RedirectToAction(nameof(Details), new { id = asset.Id });
        }
        return View("Create", model);
    }

    // GET: Asset/ShowQr/5 - QR Code Only View
    public async Task<IActionResult> ShowQr(int id)
    {
        var asset = await _repository.GetByIdAsync(id);
        if (asset == null)
        {
            return NotFound();
        }

        // QR Kod üret - Details sayfasına yönlendirecek
        var baseUrl = _configuration["BaseUrl"] ?? $"{Request.Scheme}://{Request.Host}";
        var qrUrl = $"{baseUrl.TrimEnd('/')}/Asset/Details/{asset.Id}";
        var qrCodeBase64 = GenerateQrCode(qrUrl);

        ViewBag.QrCodeBase64 = qrCodeBase64;
        ViewBag.QrUrl = qrUrl;
        ViewBag.AssetName = asset.Name;
        ViewBag.AssetId = asset.Id;

        return View(asset);
    }

    // GET: Asset/Details/5 - Full Details (for mobile scanning)
    public async Task<IActionResult> Details(int id)
    {
        var asset = await _repository.GetByIdAsync(id);
        if (asset == null)
        {
            return NotFound();
        }

        // QR Kod üret - BaseUrl'den dinamik olarak oku
        var baseUrl = _configuration["BaseUrl"] ?? $"{Request.Scheme}://{Request.Host}";
        var qrUrl = $"{baseUrl.TrimEnd('/')}/Asset/Details/{asset.Id}";
        var qrCodeBase64 = GenerateQrCode(qrUrl);

        ViewBag.QrCodeBase64 = qrCodeBase64;
        ViewBag.QrUrl = qrUrl;
        ViewBag.BaseUrl = baseUrl;

        return View(asset);
    }

    private string GenerateQrCode(string url)
    {
        using var qrGenerator = new QRCodeGenerator();
        var qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrCodeData);
        var qrCodeBytes = qrCode.GetGraphic(20);

        var imageBase64 = Convert.ToBase64String(qrCodeBytes);
        return $"data:image/png;base64,{imageBase64}";
    }
}

