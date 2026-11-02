using CodeScope.Domain.Entites;
using CodeScope.WebAPI.Models.Pagination;
using CodeScope.WebAPI.Models.Response;
using System.Text.Json;

namespace CodeScope.WebAPI.Mapping
{
    public static class CodeAnalysisMapper
    {
        public static CodeAnalysisResponseData ToSummaryDto(
        CodeAnalysis analysis)
        {
            return new CodeAnalysisResponseData
            {
                Id = analysis.Id,
                CreatedAt = analysis.CreatedAt
            };
        }

        public static CodeAnalysisDetailsResponseData ToDetailsDto(
            CodeAnalysis analysis)
        {
            return new CodeAnalysisDetailsResponseData
            {
                Id = analysis.Id,
                SourceCode = analysis.SourceCode,
                JsonResult = JsonDocument.Parse(analysis.JsonResult).RootElement,
                CreatedAt = analysis.CreatedAt
            };
        }

        public static PagedAnalysisResponseData ToPagedDto(
            IEnumerable<CodeAnalysis> analyses,
            int page,
            int pageSize,
            int totalCount)
        {
            return new PagedAnalysisResponseData
            {
                Items = analyses.Select(ToSummaryDto),
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };
        }
    }
}
