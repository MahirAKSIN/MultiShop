using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.OfferDiscountDtos;
using MultiShop.Catalog.Services.OfferDiscountServices;

namespace MultiShop.Catalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class OfferDiscountController : Controller
    {
        private readonly IOfferDiscountService _featureSliderService;
        public OfferDiscountController(IOfferDiscountService featureSliderService)
        {
            _featureSliderService = featureSliderService;
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> OfferDiscountList()
        {
            var values = await _featureSliderService.GetAllOfferDiscountAsync();
            return Ok(values);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByOfferDiscountId(string id)
        {
            var values = await _featureSliderService.GetByIdOfferDiscountDto(id);
            return Ok(values);
        }
        [HttpPost]
        public async Task<IActionResult> CreateOfferDiscount(CreateOfferDiscountDto createOfferDiscountDto)
        {
            await _featureSliderService.CreateOfferDiscountAsync(createOfferDiscountDto);
            return Ok("OfferDiscount create succes");
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteOfferDiscount(string id)
        {
            await _featureSliderService.DeleteOfferDiscountAsync(id);
            return Ok("OfferDiscount deleted succes");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateOfferDiscount(UpdateOfferDiscountDto updateOfferDiscountDto)
        {
            await _featureSliderService.UpdateOfferDiscountAsync(updateOfferDiscountDto);
            return Ok("Update OfferDiscount succes");

        }
    }
}
