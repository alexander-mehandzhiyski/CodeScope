using CodeScope.Analyzer.Abstractions;
using CodeScope.Analyzer.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeScope.Analyzer.Services
{
    public class CodeAnalyzer : ICodeAnalyzer
    {
        public CodeAnalysisResult Analyze(string sourceCode)
        {
            SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(sourceCode);

            CompilationUnitSyntax root = syntaxTree.GetCompilationUnitRoot();

            var classes = root.DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
                .Select(c => new ClassInfo
                {
                    Name = c.Identifier.Text,

                    Namespace = string.Join(".",
                    c.Ancestors()
                    .OfType<BaseNamespaceDeclarationSyntax>()
                    .Reverse()
                    .Select(n => n.Name.ToString())),

                    Methods = c.Members
                    .OfType<MethodDeclarationSyntax>()
                    .Select(m => new MethodInfo
                    {
                        Name = m.Identifier.Text,
                        ReturnType = m.ReturnType.ToString(),
                        Accessibility = GetAccessibility(m)
                    })
                    .ToList()
                });

            var interfaces = root.DescendantNodes()
                .OfType<InterfaceDeclarationSyntax>()
                .Select(i => new InterfaceInfo
                {
                    Name = i.Identifier.Text,
                    Namespace = string.Join(".",
                    i.Ancestors()
                    .OfType<BaseNamespaceDeclarationSyntax>()
                    .Reverse()
                    .Select(n => n.Name.ToString())),
                    Methods = i.Members
                    .OfType<MethodDeclarationSyntax>()
                    .Select(m => new MethodInfo
                    {
                        Name = m.Identifier.Text,
                        ReturnType = m.ReturnType.ToString(),
                        Accessibility = GetAccessibility(m)
                    })
                    .ToList()
                });

            var interfaceNames = interfaces
                .Select(i => i.Name)
                .ToHashSet();

            var relationships = root.DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
                .SelectMany(c => c.BaseList?.Types.Select(baseType => new InheritanceInfo
                {
                    SourceType = c.Identifier.Text,
                    TargetType = baseType.Type.ToString(),

                    RelationshipType = interfaceNames.Contains(baseType.Type.ToString())
                        ? "Implementation"
                        : "Inheritance"
                }) ?? Enumerable.Empty<InheritanceInfo>());


            return new CodeAnalysisResult { Classes = classes, Interfaces = interfaces, Relationships = relationships };
        }

        private static string GetAccessibility(MethodDeclarationSyntax method)
        {
            var modifier = method.Modifiers
                .FirstOrDefault(m =>
                m.IsKind(SyntaxKind.PublicKeyword) ||
                m.IsKind(SyntaxKind.PrivateKeyword) ||
                m.IsKind(SyntaxKind.ProtectedKeyword) ||
                m.IsKind(SyntaxKind.InternalKeyword));

            return modifier.IsKind(SyntaxKind.None) ? "Private": modifier.Text;
        }
    }
}
