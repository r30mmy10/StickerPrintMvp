using Microsoft.AspNetCore.Mvc;
using StickerPrintMvp.Models;
using StickerPrintMvp.Services;

namespace StickerPrintMvp.Controllers;

public class ConstructorController : Controller
{
    private readonly PriceCalculatorService _priceCalculator;
    private readonly OrderStorageService _orderStorage;
    private readonly IWebHostEnvironment _environment;

    public ConstructorController(
        PriceCalculatorService priceCalculator,
        OrderStorageService orderStorage,
        IWebHostEnvironment environment)
    {
        _priceCalculator = priceCalculator;
        _orderStorage = orderStorage;
        _environment = environment;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var model = new StickerConstructorViewModel();
        FillCalculation(model);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Calculate(StickerConstructorViewModel model)
    {
        try
        {
            await SaveImageIfUploaded(model);
            FillCalculation(model);
        }
        catch (ArgumentException exception)
        {
            model.ErrorMessage = exception.Message;
        }

        return View("Index", model);
    }

    [HttpPost]
public async Task<IActionResult> CreateOrder(StickerConstructorViewModel model)
{
    Console.WriteLine("=== CREATE ORDER START ===");
    Console.WriteLine($"WidthMm: {model.WidthMm}");
    Console.WriteLine($"HeightMm: {model.HeightMm}");
    Console.WriteLine($"Quantity: {model.Quantity}");
    Console.WriteLine($"ImagePath BEFORE save: {model.ImagePath}");
    Console.WriteLine($"Model.ImageFile is null: {model.ImageFile == null}");

    if (Request.HasFormContentType)
    {
        Console.WriteLine($"Request.Form.Files.Count: {Request.Form.Files.Count}");

        foreach (var file in Request.Form.Files)
        {
            Console.WriteLine($"Request file: name={file.Name}, fileName={file.FileName}, length={file.Length}");
        }
    }
    else
    {
        Console.WriteLine("Request has no form content type.");
    }

    try
    {
        await SaveImageIfUploaded(model);

        Console.WriteLine($"ImagePath AFTER save: {model.ImagePath}");

        FillCalculation(model);

        Console.WriteLine($"StickersPerSheet: {model.StickersPerSheet}");
        Console.WriteLine($"SheetsCount: {model.SheetsCount}");
        Console.WriteLine($"TotalPrice: {model.TotalPrice}");

        if (string.IsNullOrWhiteSpace(model.ImagePath))
        {
            Console.WriteLine("ERROR: ImagePath is empty. Returning error view.");

            model.ErrorMessage = "Загрузите изображение для макета.";
            return View("Index", model);
        }

        var order = new StickerOrder
        {
            WidthMm = model.WidthMm,
            HeightMm = model.HeightMm,
            Quantity = model.Quantity,
            StickersPerSheet = model.StickersPerSheet,
            SheetsCount = model.SheetsCount,
            TotalPrice = model.TotalPrice,
            ImagePath = model.ImagePath,
            Status = "Новый",
            CreatedAt = DateTime.Now
        };

        Console.WriteLine("Adding order to storage...");

        _orderStorage.Add(order);

        Console.WriteLine($"ORDER ADDED. Order Id: {order.Id}");

        return RedirectToAction("Success", new { id = order.Id });
    }
    catch (ArgumentException exception)
    {
        Console.WriteLine($"ARGUMENT ERROR: {exception.Message}");

        model.ErrorMessage = exception.Message;
        return View("Index", model);
    }
}
    [HttpPost]
public async Task<IActionResult> Submit(StickerConstructorViewModel model, string actionType)
{
    Console.WriteLine("=== SUBMIT START ===");
    Console.WriteLine($"ActionType: {actionType}");
    Console.WriteLine($"WidthMm: {model.WidthMm}");
    Console.WriteLine($"HeightMm: {model.HeightMm}");
    Console.WriteLine($"Quantity: {model.Quantity}");
    Console.WriteLine($"ImagePath BEFORE save: {model.ImagePath}");
    Console.WriteLine($"Model.ImageFile is null: {model.ImageFile == null}");

    if (Request.HasFormContentType)
    {
        Console.WriteLine($"Request.Form.Files.Count: {Request.Form.Files.Count}");
    }

    try
    {
        await SaveImageIfUploaded(model);

        Console.WriteLine($"ImagePath AFTER save: {model.ImagePath}");

        FillCalculation(model);
        ModelState.Clear();

        if (actionType == "calculate")
        {
            Console.WriteLine("ACTION: calculate");
            return View("Index", model);
        }

        if (actionType == "createOrder")
        {
            Console.WriteLine("ACTION: createOrder");

            if (string.IsNullOrWhiteSpace(model.ImagePath))
            {
                Console.WriteLine("ERROR: ImagePath is empty.");

                model.ErrorMessage = "Загрузите изображение для макета.";
                return View("Index", model);
            }

            var order = new StickerOrder
            {
                WidthMm = model.WidthMm,
                HeightMm = model.HeightMm,
                Quantity = model.Quantity,
                StickersPerSheet = model.StickersPerSheet,
                SheetsCount = model.SheetsCount,
                TotalPrice = model.TotalPrice,
                ImagePath = model.ImagePath,
                Status = "Новый",
                CreatedAt = DateTime.Now
            };

            _orderStorage.Add(order);

            Console.WriteLine($"ORDER ADDED. Order Id: {order.Id}");

            return RedirectToAction("Success", new { id = order.Id });
        }

        model.ErrorMessage = "Неизвестное действие формы.";
        return View("Index", model);
    }
    catch (ArgumentException exception)
    {
        Console.WriteLine($"ARGUMENT ERROR: {exception.Message}");

        model.ErrorMessage = exception.Message;
        return View("Index", model);
    }
}
    [HttpGet]
    public IActionResult Success(int id)
    {
        ViewBag.OrderId = id;
        return View();
    }

    private void FillCalculation(StickerConstructorViewModel model)
    {
        var result = _priceCalculator.Calculate(
            model.WidthMm,
            model.HeightMm,
            model.Quantity);

        model.StickersPerSheet = result.StickersPerSheet;
        model.SheetsCount = result.SheetsCount;
        model.TotalPrice = result.TotalPrice;
        model.HasCalculation = true;
    }

    private async Task SaveImageIfUploaded(StickerConstructorViewModel model)
{
    Console.WriteLine("=== SAVE IMAGE START ===");

    var imageFile = model.ImageFile;

    Console.WriteLine($"model.ImageFile is null: {imageFile == null}");

    if (imageFile != null)
    {
        Console.WriteLine($"model.ImageFile.FileName: {imageFile.FileName}");
        Console.WriteLine($"model.ImageFile.Length: {imageFile.Length}");
    }

    if ((imageFile == null || imageFile.Length == 0) &&
        Request.HasFormContentType &&
        Request.Form.Files.Count > 0)
    {
        Console.WriteLine("Trying to get file from Request.Form.Files...");

        imageFile = Request.Form.Files.FirstOrDefault(file => file.Name == "ImageFile")
                    ?? Request.Form.Files.FirstOrDefault();
    }

    if (imageFile == null || imageFile.Length == 0)
    {
        Console.WriteLine("No file found. Leaving SaveImageIfUploaded.");
        return;
    }

    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
    var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

    Console.WriteLine($"File extension: {extension}");

    if (!allowedExtensions.Contains(extension))
        throw new ArgumentException("Можно загрузить только изображения JPG, PNG или WEBP.");

    if (imageFile.Length > 5 * 1024 * 1024)
        throw new ArgumentException("Размер изображения не должен превышать 5 МБ.");

    var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");

    Console.WriteLine($"Uploads path: {uploadsPath}");

    if (!Directory.Exists(uploadsPath))
    {
        Console.WriteLine("Uploads folder does not exist. Creating...");
        Directory.CreateDirectory(uploadsPath);
    }

    var fileName = $"{Guid.NewGuid()}{extension}";
    var fullPath = Path.Combine(uploadsPath, fileName);

    Console.WriteLine($"Saving file to: {fullPath}");

    await using var stream = System.IO.File.Create(fullPath);
    await imageFile.CopyToAsync(stream);

    model.ImagePath = $"/uploads/{fileName}";

    Console.WriteLine($"Saved ImagePath: {model.ImagePath}");
}
}