using CodeScope.Analyzer.Abstractions;
using CodeScope.Analyzer.Models;
using CodeScope.WebAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeScope.WebAPI.Controllers
{

    using CodeScope.Analyzer.Models;
    using CodeScope.Application.Abstractions;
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
        public ActionResult<CodeAnalysisResult> Analyze(
            [FromBody] AnalyzeCodeRequest request)
        {
            var result = analysisService.Analyze(request.SourceCode);

            return Ok(result);
        }
    }

}
