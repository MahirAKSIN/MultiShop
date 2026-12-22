using Microsoft.AspNetCore.Mvc;
using MultiShop.DtoLayer.CatalogDtos.ProductImageDtos;
using MultiShop.DtoLayer.ProductsDtos;
using Newtonsoft.Json;

namespace MultiShop.WebUI.ViewComponents.ProductDetailViewComponents
{
    public class _ProductDetailImageSliderComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _ProductDetailImageSliderComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync(string id)
        {
            var client = _httpClientFactory.CreateClient();
            var values = new GetByIdProductImageDto();
            var responseMessage = await client.GetAsync("https://localhost:7070/api/ProductImage/ProductImageByProductId?id=" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                values = JsonConvert.DeserializeObject<GetByIdProductImageDto>(jsonData) ?? new GetByIdProductImageDto();
            }

            values.Images1 = UsableImage(values.Images1);
            values.Images2 = UsableImage(values.Images2);
            values.Images3 = UsableImage(values.Images3);
            values.Images4 = UsableImage(values.Images4);

            if (string.IsNullOrWhiteSpace(values.Images1))
            {
                var productResponse = await client.GetAsync("https://localhost:7070/api/Products/" + id);
                if (productResponse.IsSuccessStatusCode)
                {
                    var productJson = await productResponse.Content.ReadAsStringAsync();
                    var product = JsonConvert.DeserializeObject<UpdateProductDto>(productJson);
                    values.Images1 = product?.ProductImageUrl;
                }
            }

            return View(values);
        }

        private static string? UsableImage(string? image)
        {
            if (string.IsNullOrWhiteSpace(image))
            {
                return null;
            }

            if (image.StartsWith("/") || image.StartsWith("http", StringComparison.OrdinalIgnoreCase) || image.StartsWith("~/"))
            {
                return image;
            }

            return null;
        }
    }
}
