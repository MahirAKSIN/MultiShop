using Microsoft.AspNetCore.Mvc;
using MultiShop.DtoLayer.CatalogDtos.ProductDetailDtos;
using Newtonsoft.Json;

namespace MultiShop.WebUI.ViewComponents.ProductDetailViewComponents
{
    public class _ProductDetailDecriptionPartial : ViewComponent
    {

        private readonly IHttpClientFactory _httpClientFactory;

        public _ProductDetailDecriptionPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }


        public async Task<IViewComponentResult> InvokeAsync(string id)
        {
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

            return View(new UpdateProductDetailDto { ProductId = id });
        }
    }
}
