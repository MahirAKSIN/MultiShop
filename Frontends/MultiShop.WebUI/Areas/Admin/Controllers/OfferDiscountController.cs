using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiShop.DtoLayer.CatalogDtos.OfferDiscountDtos;
using Newtonsoft.Json;
using System.Text;

namespace MultiShop.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/OfferDiscount")]
    [AllowAnonymous]
    public class OfferDiscountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OfferDiscountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            ViewBag.v1 = "AnaSayfa";
            ViewBag.v2 = "Indirim Teklifleri";
            ViewBag.v3 = "Indirim Teklifleri listesi";
            ViewBag.v0 = "Indirim Teklifleri Islemleri";

            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7070/api/OfferDiscount");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultOfferDiscountDto>>(jsonData);
                return View(values ?? new List<ResultOfferDiscountDto>());
            }

            return View(new List<ResultOfferDiscountDto>());
        }
        [HttpGet]
        [Route("CreateOfferDiscount")]

        public IActionResult CreateOfferDiscount()
        {
            ViewBag.v1 = "AnaSayfa";
            ViewBag.v2 = "Indirim Teklifleri";
            ViewBag.v3 = "Indirim Teklifleri listesi";
            ViewBag.v0 = "Indirim Teklifleri Islemleri";
            return View();
        }
        [HttpPost]
        [Route("CreateOfferDiscount")]
        public async Task<IActionResult> CreateOfferDiscount(CreateOfferDiscountDto createOfferDiscountDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createOfferDiscountDto);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("https://localhost:7070/api/OfferDiscount", content);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "OfferDiscount", new { area = "Admin" });
            }

            ViewBag.v1 = "AnaSayfa";
            ViewBag.v2 = "Indirim Teklifleri";
            ViewBag.v3 = "Indirim Teklifleri listesi";
            ViewBag.v0 = "Indirim Teklifleri Islemleri";
            ViewBag.error = "Öne cıkanlar Gorseller eklenemedi. API durum kodu: " + (int)responseMessage.StatusCode;
            return View();
        }
        [Route("DeleteOfferDiscount/{id}")]

        public async Task<IActionResult> DeleteOfferDiscount(string id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync("https://localhost:7070/api/OfferDiscount?id=" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "OfferDiscount", new { area = "Admin" });
            }
            return View();
        }

        [HttpGet]
        [Route("UpdateOfferDiscount/{id}")]
        public async Task<IActionResult> UpdateOfferDiscount(string id)
        {

            ViewBag.v1 = "AnaSayfa";
            ViewBag.v2 = "Indirim Teklifleri";
            ViewBag.v3 = "Indirim Teklifleri listesi";
            ViewBag.v0 = "Indirim Teklifleri Islemleri";

            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7070/api/OfferDiscount/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateOfferDiscountDto>(jsonData);
                return View(values ?? new UpdateOfferDiscountDto { OfferDiscountId = id });
            }

            ViewBag.error = "Kategori getirilemedi. API durum kodu: " + (int)responseMessage.StatusCode;
            return View(new UpdateOfferDiscountDto { OfferDiscountId = id });
        }

        [HttpPost]
        [Route("UpdateOfferDiscount/{id}")]
        public async Task<IActionResult> UpdateOfferDiscount(UpdateOfferDiscountDto updateOfferDiscountDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateOfferDiscountDto);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("https://localhost:7070/api/OfferDiscount", content);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "OfferDiscount", new { area = "Admin" });
            }

            ViewBag.v1 = "AnaSayfa";
            ViewBag.v2 = "Indirim Teklifleri";
            ViewBag.v3 = "Indirim Teklifleri listesi";
            ViewBag.v0 = "Indirim Teklifleri Islemleri";
            ViewBag.error = "Kategori guncellenemedi. API durum kodu: " + (int)responseMessage.StatusCode;
            return View(updateOfferDiscountDto);
        }
    }
}

