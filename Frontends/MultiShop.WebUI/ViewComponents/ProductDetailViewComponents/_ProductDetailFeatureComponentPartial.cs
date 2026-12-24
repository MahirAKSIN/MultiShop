using Microsoft.AspNetCore.Mvc;
using MultiShop.DtoLayer.CommentDtos.CommentDto;
using MultiShop.DtoLayer.ProductsDtos;
using Newtonsoft.Json;

namespace MultiShop.WebUI.ViewComponents.ProductDetailViewComponents
{
    public class _ProductDetailFeatureComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _ProductDetailFeatureComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync(string id)
        {
            ViewBag.CommentCount = 0;
            var client = _httpClientFactory.CreateClient();

            if (!string.IsNullOrWhiteSpace(id))
            {
                var commentResponse = await client.GetAsync("https://localhost:7109/api/Comment/CommentlistByProductId?id=" + id);
                if (commentResponse.IsSuccessStatusCode)
                {
                    var commentJson = await commentResponse.Content.ReadAsStringAsync();
                    var comments = JsonConvert.DeserializeObject<List<ResultCommentDto>>(commentJson);
                    ViewBag.CommentCount = comments?.Count ?? 0;
                }
            }

            var responseMessage = await client.GetAsync("https://localhost:7070/api/Products/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateProductDto>(jsonData);
                return View(values ?? new UpdateProductDto());
            }

            return View(new UpdateProductDto());
        }
    }
}
