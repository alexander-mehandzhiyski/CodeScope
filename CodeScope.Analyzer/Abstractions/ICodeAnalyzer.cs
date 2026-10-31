using CodeScope.Analyzer.Models;

namespace CodeScope.Analyzer.Abstractions
{
    public interface ICodeAnalyzer
    {
        CodeAnalysisResult Analyze(string sourceCode);
    }
}
