using CodeScope.Analyzer.Abstractions;
using CodeScope.Analyzer.Models;
using CodeScope.WebAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeScope.WebAPI.Controllers
{

    using CodeScope.Analyzer.Models;
    using CodeScope.Application.Abstractions;
    using CodeScope.Domain.Entites;
    using CodeScope.WebAPI.Models;
    using Microsoft.AspNetCore.Mvc;


    [ApiController]
    [Route("api/[controller]")]
    public class AnalysisController : ControllerBase
    {
        private readonly IAnalysisService analysisService;

        public AnalysisController(IAnalysisService analysisService)
        {
            this.analysisService = analysisService;
        }

        [HttpPost]
        public async Task<ActionResult<CodeAnalysisResult>> Analyze(
            [FromBody] AnalyzeCodeRequest request)
        {
            var result = await analysisService.AnalyzeAsync(request.SourceCode);

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CodeAnalysis>>> GetAll()
        {
            var analyses = await analysisService.GetAllAsync();

            return Ok(analyses);
        }

        [HttpGet("{id}:guid")]
        public async Task<ActionResult<CodeAnalysis>> GetById(Guid id)
        {
            var analysis = await analysisService.GetByIdAsync(id);

            if (analysis == null)
            {
                return NotFound();
            }

            return Ok(analysis);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            bool deleted = await analysisService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }

}
