using CodeScope.Application.Models.Filters;
using CodeScope.Domain.Entites;

namespace CodeScope.Application.Abstractions
{
    public interface ICodeAnalysisRepository
    {
        Task AddAsync(CodeAnalysis codeAnalysis);

        Task<IEnumerable<CodeAnalysis>> GetAllAsync();

        Task<CodeAnalysis?> GetByIdAsync(Guid id);

        Task<bool> DeleteAsync(Guid id);

        Task<(IEnumerable<CodeAnalysis> Items, int TotalCount)> GetPagesAsync(int page, int pageSize, AnalysisFilter filter);
    }
}
