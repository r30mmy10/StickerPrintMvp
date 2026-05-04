namespace StickerPrintMvp.Models;

public class StickerOrder
{
    public int Id { get; set; }

    public int WidthMm { get; set; }

    public int HeightMm { get; set; }

    public int Quantity { get; set; }

    public int StickersPerSheet { get; set; }

    public int SheetsCount { get; set; }

    public decimal TotalPrice { get; set; }

    public string? ImagePath { get; set; }

    public string Status { get; set; } = "Новый";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}