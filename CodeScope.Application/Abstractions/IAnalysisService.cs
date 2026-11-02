using CodeScope.Analyzer.Models;
using CodeScope.Application.Models.Filters;
using CodeScope.Domain.Entites;
using CodeScope.WebAPI.Models.Pagination;

namespace CodeScope.Application.Abstractions
{
    public interface IAnalysisService
    {
        Task<CodeAnalysisResult> AnalyzeAsync(string sourceCode);

        Task<IEnumerable<CodeAnalysis>> GetAllAsync();

        Task<CodeAnalysis?> GetByIdAsync(Guid id);

        Task<bool> DeleteAsync(Guid id);

        Task<PagedResult<CodeAnalysis>> GetPagesAsync(int page, int pageSize, AnalysisFilter filter);
    }
}
