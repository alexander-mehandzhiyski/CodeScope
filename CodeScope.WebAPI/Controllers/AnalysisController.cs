using CodeScope.Analyzer.Abstractions;
using CodeScope.Analyzer.Models;
using Microsoft.AspNetCore.Mvc;
using static CodeScope.WebAPI.Mapping.CodeAnalysisMapper;

namespace CodeScope.WebAPI.Controllers
{

    using CodeScope.Analyzer.Models;
    using CodeScope.Application.Abstractions;
    using CodeScope.Application.Models.Filters;
    using CodeScope.Domain.Entites;
    using CodeScope.WebAPI.Mapping;
    using CodeScope.WebAPI.Models.Request;
    using CodeScope.WebAPI.Models.Response;
    using Microsoft.AspNetCore.Mvc;
    using System.Text.Json;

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
        public async Task<ActionResult<CodeAnalysisResult>> Analyze([FromBody] AnalyzeCodeRequest request)
        {
            var result = await analysisService.AnalyzeAsync(request.SourceCode);

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CodeAnalysis>>> GetAll()
        {
            var analyses = await analysisService.GetAllAsync();

            var result = analyses.Select(ToSummaryDto);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CodeAnalysis>> GetById(Guid id)
        {
            var analysis = await analysisService.GetByIdAsync(id);

            if (analysis == null)
            {
                return NotFound();
            }
                        
            return Ok(ToDetailsDto(analysis));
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

        [HttpGet("paged")]
        public async Task<ActionResult<PagedAnalysisResponseData>> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] AnalysisFilter? filter = null)
        {
            if(page < 1)
            {
                return BadRequest("Page number must be greater than 0.");
            }

            if(pageSize < 1 || pageSize > 100)
            {
                return BadRequest("Page size must be between 1 and 100.");
            }

            filter ??= new AnalysisFilter();

            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate > filter.ToDate)
            {
                return BadRequest("FromDate cannot be later than ToDate.");
            }

            if (!string.IsNullOrWhiteSpace(filter.SortBy) &&
                filter.SortBy.ToLower() != "createdat" &&
                filter.SortBy.ToLower() != "id")
            {
                return BadRequest("SortBy must be either 'createdAt' or 'id'.");
            }

            if (string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                filter.SearchTerm = null;
            }

            var pagedResult = await analysisService.GetPagesAsync(page, pageSize, filter);

            var response = ToPagedDto(pagedResult.Items, pagedResult.Page, pagedResult.PageSize, pagedResult.TotalCount);

            return Ok(response);
        }
    }

}
