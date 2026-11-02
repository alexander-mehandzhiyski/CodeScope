using CodeScope.Analyzer.Models;
using CodeScope.Domain.Entites;

namespace CodeScope.Application.Abstractions
{
    public interface IAnalysisService
    {
        Task<CodeAnalysisResult> AnalyzeAsync(string sourceCode);

        Task<IEnumerable<CodeAnalysis>> GetAllAsync();

        Task<CodeAnalysis?> GetByIdAsync(Guid id);

        Task<bool> DeleteAsync(Guid id);
    }
}
