using GitHubPortfolio.Service;
using Microsoft.AspNetCore.Mvc;

namespace GitHubPortfolio.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _service;

        public GitHubController(IGitHubService service)
        {
            _service = service;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] string? name,
            [FromQuery] string? language,
            [FromQuery] string? user)
        {
            var result = await _service.SearchRepositories(name, language, user);
            return Ok(result);
        }
        [HttpGet("portfolio")]
        public async Task<IActionResult> GetPortfolio()
        {
            var result = await _service.GetPortfolio();
            return Ok(result);
        }

    }
}