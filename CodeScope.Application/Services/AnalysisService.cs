using CodeScope.Analyzer.Abstractions;
using CodeScope.Analyzer.Models;
using CodeScope.Application.Abstractions;

namespace CodeScope.Application.Services
{
    public class AnalysisService : IAnalysisService
    {
        private readonly ICodeAnalyzer codeAnalyzer;
        public AnalysisService(ICodeAnalyzer codeAnalyzer)
        {
            this.codeAnalyzer = codeAnalyzer;
        }
        public CodeAnalysisResult Analyze(string sourceCode)
        {
            return codeAnalyzer.Analyze(sourceCode);
        }
    }
}
