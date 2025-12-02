using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dtos;
using WebApplication1.Service;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;

        public AnalyticsController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        [HttpGet("revenue/total")]
        public async Task<ActionResult<RevenueResponseDto>> GetTotalRevenue([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var revenue = await _analyticsService.GetTotalRevenueAsync(startDate.Date, endDate.Date);
            return Ok(new RevenueResponseDto { TotalReveue = revenue });
        }


        [HttpGet("customers/count")]
        public async Task<ActionResult<int>> GetCustomerCount([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var count = await _analyticsService.GetCustomerCountAsync(startDate.Date, endDate.Date);
            return Ok(count);
        }

        [HttpGet("orders/count")]
        public async Task<ActionResult<int>> GetOrderCount([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var count = await _analyticsService.GetOrderCountAsync(startDate.Date, endDate.Date);
            return Ok(count);
        }

        [HttpGet("orders/average-value")]
        public async Task<ActionResult<decimal>> GetAverageOrderValue([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var avgValue = await _analyticsService.GetAverageOrderValueAsync(startDate.Date, endDate.Date);
            return Ok(avgValue);
        }
    }
}
