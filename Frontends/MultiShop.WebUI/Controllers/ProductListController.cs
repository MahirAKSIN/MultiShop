using Microsoft.AspNetCore.Mvc;
using MultiShop.DtoLayer.CommentDtos.CommentDto;
using Newtonsoft.Json;
using System.Text;

namespace MultiShop.WebUI.Controllers
{
    public class ProductListController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductListController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Index(string id)
        {
            ViewBag.i = id;
            return View();
        }
        public IActionResult ProductList()
        {
            return View();
        }

        public async Task<IActionResult> ProductDetail(string id)
        {
            ViewBag.x = id;
            ViewBag.CommentCount = 0;

            if (!string.IsNullOrWhiteSpace(id))
            {
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.GetAsync("https://localhost:7109/api/Comment/CommentlistByProductId?id=" + id);
                if (responseMessage.IsSuccessStatusCode)
                {
                    var jsonData = await responseMessage.Content.ReadAsStringAsync();
                    var values = JsonConvert.DeserializeObject<List<ResultCommentDto>>(jsonData);
                    ViewBag.CommentCount = values?.Count ?? 0;
                }
            }

            return View();
        }

        public IActionResult UpdateProduct(string id)
        {
            return RedirectToAction("UpdateProduct", "Product", new { area = "Admin", id });
        }

        [HttpGet]
        public IActionResult AddComment(string? id)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                return RedirectToAction("ProductDetail", new { id });
            }

            return RedirectToAction("Index", "Default");
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(CreateCommentDto createCommentDto)
        {
            if (string.IsNullOrWhiteSpace(createCommentDto.ProductId) ||
                string.IsNullOrWhiteSpace(createCommentDto.NameSurname) ||
                string.IsNullOrWhiteSpace(createCommentDto.Email) ||
                string.IsNullOrWhiteSpace(createCommentDto.CommentDetail))
            {
                return RedirectToAction("ProductDetail", new { id = createCommentDto.ProductId });
            }

            createCommentDto.ImageURl = string.IsNullOrWhiteSpace(createCommentDto.ImageURl) ? "" : createCommentDto.ImageURl;
            if (createCommentDto.Rating <= 0)
            {
                createCommentDto.Rating = 5;
            }
            createCommentDto.CreatedDate = DateTime.Now;
            createCommentDto.Status = true;

            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createCommentDto);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("https://localhost:7109/api/Comment", content);
            if (responseMessage.IsSuccessStatusCode)
            {
                return Redirect("/ProductList/ProductDetail/" + createCommentDto.ProductId + "#tab-pane-3");
            }

            return RedirectToAction("ProductDetail", new { id = createCommentDto.ProductId });
        }
    }
}
