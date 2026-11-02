using CodeScope.Analyzer.Abstractions;
using CodeScope.Analyzer.Models;
using CodeScope.Application.Abstractions;
using CodeScope.Domain.Entites;
using System.Text.Json;

namespace CodeScope.Application.Services;

public class AnalysisService : IAnalysisService
{
    private readonly ICodeAnalyzer codeAnalyzer;
    private readonly ICodeAnalysisRepository analysisRepository;

    public AnalysisService(ICodeAnalyzer codeAnalyzer, ICodeAnalysisRepository analysisRepository)
    {
        this.codeAnalyzer = codeAnalyzer;
        this.analysisRepository = analysisRepository;
    }

    public CodeAnalysisResult Analyze(string sourceCode)
    {
        throw new NotImplementedException();
    }

    public async Task<CodeAnalysisResult> AnalyzeAsync(string sourceCode)
    {
        var result = codeAnalyzer.Analyze(sourceCode);

        var analysis = new CodeAnalysis
        {
            Id = Guid.NewGuid(),
            SourceCode = sourceCode,
            JsonResult = JsonSerializer.Serialize(result),
            CreatedAt = DateTime.UtcNow
        };

        await analysisRepository.AddAsync(analysis);

        return result;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await analysisRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<CodeAnalysis>> GetAllAsync()
    {
        return await analysisRepository.GetAllAsync();
    }

    public async Task<CodeAnalysis?> GetByIdAsync(Guid id)
    {
        return await analysisRepository.GetByIdAsync(id);
    }
}