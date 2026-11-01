using CodeScope.Analyzer.Models;

namespace CodeScope.Application.Abstractions
{
    public interface IAnalysisService
    {
        CodeAnalysisResult Analyze(string sourceCode);
    }
}
