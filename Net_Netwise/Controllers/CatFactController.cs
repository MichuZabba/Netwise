using Microsoft.AspNetCore.Mvc;
using Net_Netwise.Domain.Dto;
using Net_Netwise.Domain.Interfaces;

namespace Net_Netwise.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatFactController :ControllerBase
    {
        private readonly ICatFactService _catFactService;
        private readonly HttpClient _httpClient;

        public CatFactController(ICatFactService catFactService, HttpClient httpClient)
        {
            _catFactService = catFactService;
            _httpClient = httpClient;
        }

        [HttpPost("fetch")]
        public async Task<IActionResult> FetchCatFact()
        {
            var data = await _httpClient.GetFromJsonAsync<CatFactResponse>("https://catfact.ninja/fact");

            if (data.Fact != null)
            {
                await _catFactService.ProccesAndSaveAsync(data);
                return Ok(data);
            }
            return BadRequest();
        }
    }
}
