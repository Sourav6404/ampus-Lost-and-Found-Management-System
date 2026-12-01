using System.Diagnostics;
using CampusLostFound.Application.Interfaces;
using CampusLostFound.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CampusLostFound.Web.Controllers;

public class HomeController : Controller
{
    private readonly IItemService _itemService;

    public HomeController(IItemService itemService)
    {
        _itemService = itemService;
    }

    public async Task<IActionResult> Index()
    {
        var recentItems = await _itemService.GetPublicFeedAsync();
        return View(recentItems.Take(6).ToList());
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
