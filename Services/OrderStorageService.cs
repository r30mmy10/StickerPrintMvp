using StickerPrintMvp.Models;

namespace StickerPrintMvp.Services;

public class OrderStorageService
{
    private readonly List<StickerOrder> _orders = new();
    private int _nextId = 1;

    public StickerOrder Add(StickerOrder order)
    {
        order.Id = _nextId++;
        _orders.Add(order);
        return order;
    }

    public IReadOnlyList<StickerOrder> GetAll()
    {
        return _orders
            .OrderByDescending(order => order.CreatedAt)
            .ToList();
    }
}