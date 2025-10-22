using Microsoft.AspNetCore.Mvc;
using ImprovePerformanceAPI.HomeModels;

namespace ImprovePerformanceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        private static HomeData _currentData = new HomeData
        {
            Value1 = "10",
            Value2 = "5",
            Value3 = "11"
        };
        [HttpGet]
        public IActionResult Get() => Ok(_currentData);

        [HttpPut]
        public IActionResult Update([FromBody] HomeData updatedData)
        {
            if (updatedData == null)
            {
                return BadRequest("Data is null");
            }
            _currentData.Value1 = updatedData.Value1 ?? null;
            _currentData.Value2 = updatedData.Value2 ?? null;
            _currentData.Value3 = updatedData.Value3 ?? null;
            
            return Ok(_currentData);
        }
    }
}