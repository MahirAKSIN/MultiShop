using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.BrandDtos;
using MultiShop.Catalog.Services.BrandServices;

namespace MultiShop.Catalog.Controllers
{
    [AllowAnonymous]

    // [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : Controller
    {
        private readonly IBrandService _brandCollection;
        public BrandController(IBrandService brandService)
        {
            _brandCollection = brandService;
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> BrandList()
        {
            var values = await _brandCollection.GetAllCategoriesAsync();
            return Ok(values);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByBrandId(string id)
        {
            var values = await _brandCollection.GetByIdBrandDto(id);
            return Ok(values);
        }
        [HttpPost]
        public async Task<IActionResult> CreateBrand(CreateBrandDto createBrandDto)
        {
            await _brandCollection.CreateBrandAsync(createBrandDto);
            return Ok("Brand create succes");
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteBrand(string id)
        {
            await _brandCollection.DeleteBrandAsync(id);
            return Ok("Brand deleted succes");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateBrand(UpdateBrandDto updateBrandDto)
        {
            await _brandCollection.UpdateBrandAsync(updateBrandDto);
            return Ok("Update Brand succes");

        }
    }
}
