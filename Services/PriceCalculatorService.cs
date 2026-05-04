namespace StickerPrintMvp.Services;

public class PriceCalculatorService
{
    private const int SheetWidthMm = 320;
    private const int SheetHeightMm = 450;
    private const decimal SheetPrice = 100m;

    public PriceCalculationResult Calculate(int widthMm, int heightMm, int quantity)
    {
        if (widthMm <= 0)
            throw new ArgumentException("Ширина наклейки должна быть больше нуля.");

        if (heightMm <= 0)
            throw new ArgumentException("Высота наклейки должна быть больше нуля.");

        if (quantity <= 0)
            throw new ArgumentException("Количество должно быть больше нуля.");

        var stickersPerRow = SheetWidthMm / widthMm;
        var stickersPerColumn = SheetHeightMm / heightMm;
        var stickersPerSheet = stickersPerRow * stickersPerColumn;

        if (stickersPerSheet <= 0)
            throw new ArgumentException("Наклейка слишком большая для листа 320 × 450 мм.");

        var sheetsCount = (int)Math.Ceiling((double)quantity / stickersPerSheet);
        var totalPrice = sheetsCount * SheetPrice;

        return new PriceCalculationResult
        {
            StickersPerSheet = stickersPerSheet,
            SheetsCount = sheetsCount,
            TotalPrice = totalPrice
        };
    }
}

public class PriceCalculationResult
{
    public int StickersPerSheet { get; set; }

    public int SheetsCount { get; set; }

    public decimal TotalPrice { get; set; }
}