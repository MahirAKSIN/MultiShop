using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiShop.DtoLayer.CatalogDtos.ProductDetailDtos;
using Newtonsoft.Json;
using System.Text;

namespace MultiShop.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/ProductDetail")]
    [AllowAnonymous]
    public class ProductDetailController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductDetailController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        [Route("UpdateProductDetail")]
        [Route("UpdateProductDetail/{id}")]
        public async Task<IActionResult> UpdateProductDetail(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return RedirectToAction("ProductWithCategory", "Product", new { area = "Admin" });
            }

            ViewBag.v1 = "AnaSayfa";
            ViewBag.v2 = "ProductDetailler";
            ViewBag.v3 = "ProductDetail Guncelleme";
            ViewBag.v0 = "ProductDetail Islemleri";

            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7070/api/ProductDetail/GetProductDetailByProductId?id=" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateProductDetailDto>(jsonData);
                if (values == null || string.IsNullOrWhiteSpace(values.ProductDetailId))
                {
                    return View(new UpdateProductDetailDto { ProductId = id });
                }

                if (string.IsNullOrWhiteSpace(values.ProductId))
                {
                    values.ProductId = id;
                }

                return View(values);
            }

            ViewBag.error = "ProductDetail getirilemedi. API durum kodu: " + (int)responseMessage.StatusCode;
            return View(new UpdateProductDetailDto { ProductId = id });
        }

        [HttpPost]
        [Route("UpdateProductDetail")]
        [Route("UpdateProductDetail/{id}")]
        public async Task<IActionResult> UpdateProductDetail(UpdateProductDetailDto updateProductDetailDto, string? id)
        {
            if (string.IsNullOrWhiteSpace(updateProductDetailDto.ProductId))
            {
                updateProductDetailDto.ProductId = id;
            }

            if (string.IsNullOrWhiteSpace(updateProductDetailDto.ProductId))
            {
                return RedirectToAction("ProductWithCategory", "Product", new { area = "Admin" });
            }

            updateProductDetailDto.ProductDescription ??= string.Empty;
            updateProductDetailDto.ProductInfo ??= string.Empty;

            var client = _httpClientFactory.CreateClient();
            HttpResponseMessage responseMessage;

            if (string.IsNullOrWhiteSpace(updateProductDetailDto.ProductDetailId))
            {
                var createProductDetailDto = new CreateProductDetailDto
                {
                    ProductId = updateProductDetailDto.ProductId,
                    ProductDescription = updateProductDetailDto.ProductDescription,
                    ProductInfo = updateProductDetailDto.ProductInfo
                };
                var createJson = JsonConvert.SerializeObject(createProductDetailDto);
                var createContent = new StringContent(createJson, Encoding.UTF8, "application/json");
                responseMessage = await client.PostAsync("https://localhost:7070/api/ProductDetail", createContent);
            }
            else
            {
                var jsonData = JsonConvert.SerializeObject(updateProductDetailDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                responseMessage = await client.PutAsync("https://localhost:7070/api/ProductDetail", content);
            }

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("ProductWithCategory", "Product", new { area = "Admin" });
            }

            ViewBag.v1 = "AnaSayfa";
            ViewBag.v2 = "ProductDetailler";
            ViewBag.v3 = "ProductDetail Guncelleme";
            ViewBag.v0 = "ProductDetail Islemleri";
            ViewBag.error = "ProductDetail kaydedilemedi. API durum kodu: " + (int)responseMessage.StatusCode;
            return View(updateProductDetailDto);
        }
    }
}
