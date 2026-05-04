using Microsoft.AspNetCore.Http;

namespace StickerPrintMvp.Models;

public class StickerConstructorViewModel
{
    public int WidthMm { get; set; } = 80;

    public int HeightMm { get; set; } = 50;

    public int Quantity { get; set; } = 100;

    public IFormFile? ImageFile { get; set; }

    public string? ImagePath { get; set; }

    public int StickersPerSheet { get; set; }

    public int SheetsCount { get; set; }

    public decimal TotalPrice { get; set; }

    public string? ErrorMessage { get; set; }

    public bool HasCalculation { get; set; }
}