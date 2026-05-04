using Microsoft.AspNetCore.Mvc;
using StickerPrintMvp.Services;

namespace StickerPrintMvp.Controllers;

public class OrdersController : Controller
{
    private readonly OrderStorageService _orderStorage;

    public OrdersController(OrderStorageService orderStorage)
    {
        _orderStorage = orderStorage;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var orders = _orderStorage.GetAll();
        return View(orders);
    }
}