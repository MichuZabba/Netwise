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
        private readonly IFactQueue _factQueue;

        public CatFactController(ICatFactService catFactService, HttpClient httpClient, IFactQueue factQueue)
        {
            _catFactService = catFactService;
            _httpClient = httpClient;
            _factQueue = factQueue;
        }

        [HttpPost("fetch")]
        public async Task<IActionResult> FetchCatFact()
        {
            var data = await _httpClient.GetFromJsonAsync<CatFactResponse>("https://catfact.ninja/fact");

            if (data!.Fact != null)
            {
                await _factQueue.EnqueueFactAsync(data.Fact!);
                return Ok(data);
            }
            return BadRequest();
        }
    }
}
