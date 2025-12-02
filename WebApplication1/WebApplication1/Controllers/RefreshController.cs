using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Service;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RefreshController : ControllerBase
    {
        private readonly IDataRefreshService _dataRefreshService;

        public RefreshController(IDataRefreshService dataRefreshService)
        {
            _dataRefreshService = dataRefreshService;
        }

        [HttpPost("data")]
        public async Task<IActionResult> RefreshData([FromForm] IFormFile csvFile)
        {
            if (csvFile == null || csvFile.Length == 0)
                return BadRequest("CSV file is required");

            var filePath = Path.Combine(Path.GetTempPath(), $"sales_{Guid.NewGuid()}.csv");
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await csvFile.CopyToAsync(stream);
            }

            var result = await _dataRefreshService.RefreshDataAsync(filePath);
            System.IO.File.Delete(filePath);

            return Ok(new { message = result });
        }
    }
}
