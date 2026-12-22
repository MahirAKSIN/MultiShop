using Microsoft.AspNetCore.Mvc;

namespace MultiShop.WebUI.Controllers
{
    public class ProductListController : Controller
    {
        public IActionResult Index(string id)
        {
            ViewBag.i = id;
            return View();
        }
        public IActionResult ProductList()
        {
            return View();
        }

        public IActionResult ProductDetail(string id)
        {
            ViewBag.x = id;
            return View();
        }

        public IActionResult UpdateProduct(string id)
        {
            return RedirectToAction("UpdateProduct", "Product", new { area = "Admin", id });
        }
    }
}
