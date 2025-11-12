using Microsoft.AspNetCore.Mvc;
using Sales.Service.Interfaces;

namespace Sales.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly ISalesAnalysisService _salesService;

        public SalesController(ISalesAnalysisService salesService)
        {
            _salesService = salesService;
        }

        [HttpPost("analyze-csv")]
        public async Task<IActionResult> AnalyzeCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required.");

            using var stream = file.OpenReadStream();
            var summary = await _salesService.SummarizeCsvData(stream);

            if (summary == null)
                return BadRequest("File has no records.");
                
            return Ok(summary);
        }
    }
}