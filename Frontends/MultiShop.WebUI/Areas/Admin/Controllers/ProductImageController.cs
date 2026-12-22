using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiShop.DtoLayer.CatalogDtos.ProductImageDtos;
using Newtonsoft.Json;
using System.Text;

namespace MultiShop.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/ProductImage")]
    [AllowAnonymous]
    public class ProductImageController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductImageController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        [Route("ProductImageDetail/{id}")]
        public async Task<IActionResult> ProductImageDetail(string id)
        {
            ViewBag.v1 = "AnaSayfa";
            ViewBag.v2 = "Urun Gorselleri";
            ViewBag.v3 = "Urun Gorselleri Guncelleme";
            ViewBag.v0 = "Urun Gorselleri Islemleri";

            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7070/api/ProductImage/ProductImageByProductId?id=" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateProductImageDto>(jsonData);
                if (values == null || string.IsNullOrWhiteSpace(values.ProductImageId))
                {
                    return View(new UpdateProductImageDto { ProductId = id });
                }

                if (string.IsNullOrWhiteSpace(values.ProductId))
                {
                    values.ProductId = id;
                }

                return View(values);
            }

            ViewBag.error = "Urun Gorselleri getirilemedi. API durum kodu: " + (int)responseMessage.StatusCode;
            return View(new UpdateProductImageDto { ProductId = id });
        }

        [HttpPost]
        [Route("ProductImageDetail/{id}")]
        public async Task<IActionResult> ProductImageDetail(string id, UpdateProductImageDto updateProductImageDto)
        {
            if (string.IsNullOrWhiteSpace(updateProductImageDto.ProductId))
            {
                updateProductImageDto.ProductId = id;
            }

            var client = _httpClientFactory.CreateClient();
            HttpResponseMessage responseMessage;

            if (string.IsNullOrWhiteSpace(updateProductImageDto.ProductImageId))
            {
                var createProductImageDto = new CreateProductImageDto
                {
                    ProductId = updateProductImageDto.ProductId,
                    Images1 = updateProductImageDto.Images1,
                    Images2 = updateProductImageDto.Images2,
                    Images3 = updateProductImageDto.Images3,
                    Images4 = updateProductImageDto.Images4
                };
                var createJson = JsonConvert.SerializeObject(createProductImageDto);
                var createContent = new StringContent(createJson, Encoding.UTF8, "application/json");
                responseMessage = await client.PostAsync("https://localhost:7070/api/ProductImage", createContent);
            }
            else
            {
                var jsonData = JsonConvert.SerializeObject(updateProductImageDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                responseMessage = await client.PutAsync("https://localhost:7070/api/ProductImage", content);
            }

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("ProductWithCategory", "Product", new { area = "Admin" });
            }

            ViewBag.v1 = "AnaSayfa";
            ViewBag.v2 = "Urun Gorselleri";
            ViewBag.v3 = "Urun Gorselleri Guncelleme";
            ViewBag.v0 = "Urun Gorselleri Islemleri";
            ViewBag.error = "Urun Gorselleri kaydedilemedi. API durum kodu: " + (int)responseMessage.StatusCode;
            return View(updateProductImageDto);
        }
    }
}
