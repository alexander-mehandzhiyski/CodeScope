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

            var trustedAssemblies = (string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!;

            var references = trustedAssemblies
                .Split(Path.PathSeparator)
                .Select(path => MetadataReference.CreateFromFile(path));

            var compilation = CSharpCompilation.Create(
                "CodeScopeAnalysis",
                new[] { syntaxTree },
                references,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

            var semanticModel = compilation.GetSemanticModel(syntaxTree);

            var classes = root.DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
                .Select(c => 
                {
                    var symbol = semanticModel.GetDeclaredSymbol(c);

                    return new ClassInfo
                    {
                        Name = c.Identifier.Text,

                        FullName = symbol?.ToDisplayString() ?? string.Empty,
                        
                        Namespace = string.Join(".",
                        c.Ancestors()
                            .OfType<BaseNamespaceDeclarationSyntax>()
                            .Reverse()
                            .Select(ns => ns.Name.ToString())),

                        Methods = c.Members
                        .OfType<MethodDeclarationSyntax>()
                        .Select(m => new MethodInfo
                        {
                            Name = m.Identifier.Text,
                            ReturnType = semanticModel
                            .GetTypeInfo(m.ReturnType)
                            .Type?
                            .ToDisplayString() ?? m.ReturnType.ToString(),
                            Accessibility = GetAccessibility(m),

                            Parameters = m.ParameterList.Parameters
                            .Select(p => new ParameterInfo
                            {
                                Name = p.Identifier.Text,
                                Type = semanticModel
                                    .GetTypeInfo(p.Type!)
                                    .Type?
                                    .ToDisplayString() ?? p.Type?.ToString() ?? string.Empty
                            })
                        }),

                        Properties = c.Members
                        .OfType<PropertyDeclarationSyntax>()
                        .Select(p => new PropertyInfo
                        {
                            Name = p.Identifier.Text,

                            Type = semanticModel
                                .GetTypeInfo(p.Type)
                                .Type?
                                .ToDisplayString() ?? p.Type.ToString(),

                            Accessibility = GetPropertyAccessibility(p)
                        }),

                        Fields = c.Members
                        .OfType<FieldDeclarationSyntax>()
                        .SelectMany(f => f.Declaration.Variables.Select(v => new FieldInfo
                        {
                            Name = v.Identifier.Text,

                            Type = semanticModel
                                .GetTypeInfo(f.Declaration.Type)
                                .Type?
                                .ToDisplayString() ?? f.Declaration.Type.ToString(),

                            Accessibility = GetFieldAccessibility(f)
                        })),

                        Constructors = c.Members
                        .OfType<ConstructorDeclarationSyntax>()
                        .Select(ctor => new ConstructorInfo
                        {
                            Name = ctor.Identifier.Text,
                            Accessability = GetConstructorAccessibility(ctor),
                            Parameters = ctor.ParameterList.Parameters
                            .Select(p => new ParameterInfo
                            {
                                Name = p.Identifier.Text,
                                Type = semanticModel
                                    .GetTypeInfo(p.Type!)
                                    .Type?
                                    .ToDisplayString() ?? p.Type?.ToString() ?? string.Empty
                            })
                        })
                        .ToList()
                    };
                });

            var interfaces = root.DescendantNodes()
                .OfType<InterfaceDeclarationSyntax>()
                .Select(i => 
                {
                    var symbol = semanticModel.GetDeclaredSymbol(i);

                    return new InterfaceInfo
                    {
                        Name = i.Identifier.Text,

                        FullName = symbol?.ToDisplayString() ?? string.Empty,

                        Namespace = string.Join(".",
                        i.Ancestors()
                            .OfType<BaseNamespaceDeclarationSyntax>()
                            .Reverse()
                            .Select(ns => ns.Name.ToString())),

                                    Methods = i.Members
                        .OfType<MethodDeclarationSyntax>()
                        .Select(m => new MethodInfo
                        {
                            Name = m.Identifier.Text,
                            ReturnType = semanticModel
                                .GetTypeInfo(m.ReturnType)
                                .Type?
                                .ToDisplayString() ?? m.ReturnType.ToString(),
                            Accessibility = GetAccessibility(m),
                            Parameters = m.ParameterList.Parameters
                            .Select(p => new ParameterInfo
                            {
                                Name = p.Identifier.Text,
                                Type = semanticModel
                                    .GetTypeInfo(p.Type!)
                                    .Type?
                                    .ToDisplayString() ?? p.Type?.ToString() ?? string.Empty
                            })
                        }),
                        Properties = i.Members
                        .OfType<PropertyDeclarationSyntax>()
                        .Select(p => new PropertyInfo
                        {
                            Name = p.Identifier.Text,

                            Type = semanticModel
                                .GetTypeInfo(p.Type)
                                .Type?
                                .ToDisplayString() ?? p.Type.ToString(),

                            Accessibility = GetPropertyAccessibility(p)
                        })
                        .ToList()
                    };
                });

            var interfaceNames = interfaces
                .Select(i => i.Name)
                .ToHashSet();

            var relationships = root.DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
                .SelectMany(c => c.BaseList?.Types.Select(baseType =>
                {
                    var symbol = semanticModel
                        .GetSymbolInfo(baseType.Type)
                        .Symbol as INamedTypeSymbol;

                    return new InheritanceInfo
                    {
                        SourceType = semanticModel
                            .GetDeclaredSymbol(c)?
                            .ToDisplayString() ?? string.Empty,

                        TargetType = symbol?.ToDisplayString() ?? string.Empty,

                        RelationshipType = symbol?.TypeKind == TypeKind.Interface
                            ? "Implementation"
                            : "Inheritance"
                    };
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

        private static string GetPropertyAccessibility(PropertyDeclarationSyntax property)
        {
            var modifier = property.Modifiers
                .FirstOrDefault(m =>
                    m.IsKind(SyntaxKind.PublicKeyword) ||
                    m.IsKind(SyntaxKind.PrivateKeyword) ||
                    m.IsKind(SyntaxKind.ProtectedKeyword) ||
                    m.IsKind(SyntaxKind.InternalKeyword));

            if (!modifier.IsKind(SyntaxKind.None))
            {
                return modifier.Text;
            }

            return property.Ancestors()
                .OfType<InterfaceDeclarationSyntax>()
                .Any()
                    ? "public"
                    : "private";
        }

        private static string GetFieldAccessibility(FieldDeclarationSyntax field)
        {
            var modifier = field.Modifiers
                .FirstOrDefault(m =>
                    m.IsKind(SyntaxKind.PublicKeyword) ||
                    m.IsKind(SyntaxKind.PrivateKeyword) ||
                    m.IsKind(SyntaxKind.ProtectedKeyword) ||
                    m.IsKind(SyntaxKind.InternalKeyword));

            return modifier.IsKind(SyntaxKind.None)
                ? "private"
                : modifier.Text;
        }

        private static string GetConstructorAccessibility(ConstructorDeclarationSyntax constructor)
        {
            var modifier = constructor.Modifiers
                .FirstOrDefault(m =>
                    m.IsKind(SyntaxKind.PublicKeyword) ||
                    m.IsKind(SyntaxKind.PrivateKeyword) ||
                    m.IsKind(SyntaxKind.ProtectedKeyword) ||
                    m.IsKind(SyntaxKind.InternalKeyword));
            return modifier.IsKind(SyntaxKind.None)
                ? "private"
                : modifier.Text;
        }
    }
}
