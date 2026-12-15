using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.AboutDtos;
using MultiShop.Catalog.Services.AboutServices;

namespace MultiShop.Catalog.Controllers
{
    [AllowAnonymous]

    // [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AboutController : Controller
    {
        private readonly IAboutService _aboutCollection;
        public AboutController(IAboutService aboutService)
        {
            _aboutCollection = aboutService;
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> AboutList()
        {
            var values = await _aboutCollection.GetAllAboutsAsync();
            return Ok(values);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByAboutId(string id)
        {
            var values = await _aboutCollection.GetByIdAboutDto(id);
            return Ok(values);
        }
        [HttpPost]
        public async Task<IActionResult> CreateAbout(CreateAboutDto createAboutDto)
        {
            await _aboutCollection.CreateAboutAsync(createAboutDto);
            return Ok("About create succes");
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteAbout(string id)
        {
            await _aboutCollection.DeleteAboutAsync(id);
            return Ok("About deleted succes");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAbout(UpdateAboutDto updateAboutDto)
        {
            await _aboutCollection.UpdateAboutAsync(updateAboutDto);
            return Ok("Update About succes");

        }
    }
}
