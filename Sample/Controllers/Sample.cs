using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace Sample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class Sample : ControllerBase
    {
        public readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public Sample(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        [HttpGet("facts/random")]
        public async Task<IActionResult> Facts()
        {
            var baseUrl = _configuration["ApiSettings:FactApiBaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl)) 
                return BadRequest("API base URL is missing.");
            
            var response = await _httpClient.GetAsync($"{baseUrl}/api/v2/facts/random?language=en");
            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, "Failed to Fetch");
            
            var data = await response.Content.ReadAsStringAsync();

            return Content(data, "application/json");
        }

        [HttpGet("facts/today")]
        public async Task<IActionResult> TodayFact()
        {
            var baseUrl = _configuration["ApiSettings:FactApiBaseUrl"];

            var response = await _httpClient.GetAsync($"{baseUrl}/api/v2/facts/today?language=en");
            if (string.IsNullOrWhiteSpace(baseUrl))
                return BadRequest("API base URL is missing.");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, "Failed to Fetch");

            var data = await response.Content.ReadAsStringAsync();

            return Content(data, "text/plain");
        }
    }
}
