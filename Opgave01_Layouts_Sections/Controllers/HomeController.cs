using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Lektion08_Layouts_PartialView_Components.Models;

namespace Lektion08_Layouts_PartialView_Components.Controllers;

public class HomeController : Controller {
    public IActionResult Index() {
        return View();
    }

    public IActionResult Sale() {
        return View();
    }

    public IActionResult MoreSales() {
        return View();

    }
    
    public IActionResult Buy() {
        return View();
    }
    
    public IActionResult BuyAndSell() {
        return View();
    }
}