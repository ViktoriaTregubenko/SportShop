using Microsoft.AspNetCore.Mvc;
using SportShop.Models;
using SportShop.Services;
using System.Threading.Tasks;
public class HomeController : Controller
{
    private readonly IProductService _productService;

    public HomeController(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Breadcrumbs = new List<Breadcrumb>
        {
            new() { Text = "Главная", IsActive = true }
        };
        
        var products = await _productService.GetProducts();
        return View(products);
    }
}