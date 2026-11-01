using CodeScope.Analyzer.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeScope.Analyzer.Services
{
    public class DependancyAnalyzer
    {
        public IEnumerable<DependancyInfo> Analyze(SyntaxNode root, SemanticModel semanticModel)
        {
            var fieldDependancies = AnalyzeFields(root, semanticModel);
            var propertyDependancies = AnalyzeProperties(root, semanticModel);
            var constructorDependancies = AnalyzeConstructors(root, semanticModel);
            var methodDependancies = AnalyzeMethods(root, semanticModel);
            var methodReturnDependancies = AnalyzeMethodReturns(root, semanticModel);
            var localVariableDependancies = AnalyzeLocalVariables(root, semanticModel);
            var objectCreationDependancies = AnalyzeObjectCreations(root, semanticModel);
            return fieldDependancies
                .Concat(propertyDependancies)
                .Concat(constructorDependancies)
                .Concat(methodDependancies)
                .Concat(methodReturnDependancies)
                .Concat(localVariableDependancies)
                .Concat(objectCreationDependancies)
                .ToList();
        }

        private IEnumerable<DependancyInfo> AnalyzeFields(SyntaxNode root, SemanticModel model)
        {
            return root.DescendantNodes()
                .OfType<FieldDeclarationSyntax>()
                .SelectMany(field => field.Declaration.Variables.Select(variable =>
                {
                    var sourceDeclaration = field.Ancestors()
                        .OfType<BaseTypeDeclarationSyntax>()
                        .FirstOrDefault();

                    var sourceSymbol = sourceDeclaration is null
                        ? null
                        : model.GetDeclaredSymbol(sourceDeclaration);

                    var fieldSymbol = model.GetDeclaredSymbol(variable) as IFieldSymbol;

                    if (sourceSymbol is null || fieldSymbol is null)
                    {
                        return Enumerable.Empty<DependancyInfo>();
                    }

                    var targetTypes = new List<INamedTypeSymbol>();

                    void CollectTypes(ITypeSymbol type)
                    {
                        if (type is IArrayTypeSymbol arrayType)
                        {
                            CollectTypes(arrayType.ElementType);
                        }
                        else if (type is INamedTypeSymbol namedType)
                        {
                            if (namedType.Locations.Any(location => location.IsInSource))
                            {
                                targetTypes.Add(namedType);
                            }

                            foreach (var typeArgument in namedType.TypeArguments)
                            {
                                CollectTypes(typeArgument);
                            }
                        }
                    }

                    CollectTypes(fieldSymbol.Type);

                    return targetTypes.Select(targetSymbol => new DependancyInfo
                    {
                        SourceType = sourceSymbol.ToDisplayString(),
                        TargetType = targetSymbol.ToDisplayString(),
                        DependancyType = "Field"
                    });
                }))
                .SelectMany(dependencies => dependencies)
                .ToList();
        }

        private IEnumerable<DependancyInfo> AnalyzeProperties(SyntaxNode root, SemanticModel semanticModel)
        {
            var dependencies = new List<DependancyInfo>();

            var properties = root.DescendantNodes()
                .OfType<PropertyDeclarationSyntax>();

            foreach (var property in properties)
            {
                var sourceDeclaration = property.Ancestors()
                    .OfType<BaseTypeDeclarationSyntax>()
                    .FirstOrDefault();

                var sourceSymbol = sourceDeclaration is null
                    ? null
                    : semanticModel.GetDeclaredSymbol(sourceDeclaration);

                var propertySymbol = semanticModel.GetDeclaredSymbol(property)
                    as IPropertySymbol;

                if (sourceSymbol is null || propertySymbol is null)
                {
                    continue;
                }

                var targetTypes = new List<INamedTypeSymbol>();

                void CollectTypes(ITypeSymbol type)
                {
                    if (type is IArrayTypeSymbol arrayType)
                    {
                        CollectTypes(arrayType.ElementType);
                    }
                    else if (type is INamedTypeSymbol namedType)
                    {
                        if (namedType.Locations.Any(location => location.IsInSource))
                        {
                            targetTypes.Add(namedType);
                        }

                        foreach (var typeArgument in namedType.TypeArguments)
                        {
                            CollectTypes(typeArgument);
                        }
                    }
                }

                CollectTypes(propertySymbol.Type);

                foreach (var targetSymbol in targetTypes)
                {
                    dependencies.Add(new DependancyInfo
                    {
                        SourceType = sourceSymbol.ToDisplayString(),
                        TargetType = targetSymbol.ToDisplayString(),
                        DependancyType = "Property"
                    });
                }
            }

            return dependencies;
        }
        private IEnumerable<DependancyInfo> AnalyzeConstructors(SyntaxNode root, SemanticModel semanticModel)
        {
            var dependencies = new List<DependancyInfo>();

            var constructors = root.DescendantNodes()
                .OfType<ConstructorDeclarationSyntax>();

            foreach (var constructor in constructors)
            {
                var sourceDeclaration = constructor.Ancestors()
                    .OfType<BaseTypeDeclarationSyntax>()
                    .FirstOrDefault();

                var sourceSymbol = sourceDeclaration is null
                    ? null
                    : semanticModel.GetDeclaredSymbol(sourceDeclaration);

                var constructorSymbol =
                    semanticModel.GetDeclaredSymbol(constructor) as IMethodSymbol;

                if (sourceSymbol is null || constructorSymbol is null)
                {
                    continue;
                }

                foreach (var parameter in constructorSymbol.Parameters)
                {
                    var targetTypes = new List<INamedTypeSymbol>();

                    void CollectTypes(ITypeSymbol type)
                    {
                        if (type is IArrayTypeSymbol arrayType)
                        {
                            CollectTypes(arrayType.ElementType);
                        }
                        else if (type is INamedTypeSymbol namedType)
                        {
                            if (namedType.Locations.Any(location =>
                                location.IsInSource))
                            {
                                targetTypes.Add(namedType);
                            }

                            foreach (var typeArgument in namedType.TypeArguments)
                            {
                                CollectTypes(typeArgument);
                            }
                        }
                    }

                    CollectTypes(parameter.Type);

                    foreach (var targetSymbol in targetTypes)
                    {
                        dependencies.Add(new DependancyInfo
                        {
                            SourceType = sourceSymbol.ToDisplayString(),
                            TargetType = targetSymbol.ToDisplayString(),
                            DependancyType = "Constructor"
                        });
                    }
                }
            }

            return dependencies;
        }

        private IEnumerable<DependancyInfo> AnalyzeMethods(SyntaxNode root, SemanticModel semanticModel)
        {
            var dependencies = new List<DependancyInfo>();

            var methods = root.DescendantNodes()
                .OfType<MethodDeclarationSyntax>();

            foreach (var method in methods)
            {
                var sourceDeclaration = method.Ancestors()
                    .OfType<BaseTypeDeclarationSyntax>()
                    .FirstOrDefault();

                var sourceSymbol = sourceDeclaration is null
                    ? null
                    : semanticModel.GetDeclaredSymbol(sourceDeclaration);

                var methodSymbol =
                    semanticModel.GetDeclaredSymbol(method) as IMethodSymbol;

                if (sourceSymbol is null || methodSymbol is null)
                    continue;

                foreach (var parameter in methodSymbol.Parameters)
                {
                    var targetTypes = new List<INamedTypeSymbol>();

                    void CollectTypes(ITypeSymbol type)
                    {
                        if (type is IArrayTypeSymbol arrayType)
                        {
                            CollectTypes(arrayType.ElementType);
                        }
                        else if (type is INamedTypeSymbol namedType)
                        {
                            if (namedType.Locations.Any(l => l.IsInSource))
                                targetTypes.Add(namedType);

                            foreach (var argument in namedType.TypeArguments)
                                CollectTypes(argument);
                        }
                    }

                    CollectTypes(parameter.Type);

                    foreach (var target in targetTypes)
                    {
                        dependencies.Add(new DependancyInfo
                        {
                            SourceType = sourceSymbol.ToDisplayString(),
                            TargetType = target.ToDisplayString(),
                            DependancyType = "MethodParameter"
                        });
                    }
                }
            }

            return dependencies;
        }

        private IEnumerable<DependancyInfo> AnalyzeMethodReturns(SyntaxNode root, SemanticModel semanticModel)
        {
            var dependencies = new List<DependancyInfo>();

            var methods = root.DescendantNodes()
                .OfType<MethodDeclarationSyntax>();

            foreach (var method in methods)
            {
                var sourceDeclaration = method.Ancestors()
                    .OfType<BaseTypeDeclarationSyntax>()
                    .FirstOrDefault();

                var sourceSymbol = sourceDeclaration is null
                    ? null
                    : semanticModel.GetDeclaredSymbol(sourceDeclaration);

                var methodSymbol =
                    semanticModel.GetDeclaredSymbol(method) as IMethodSymbol;

                if (sourceSymbol is null || methodSymbol is null)
                    continue;

                var targetTypes = new List<INamedTypeSymbol>();

                void CollectTypes(ITypeSymbol type)
                {
                    if (type is IArrayTypeSymbol arrayType)
                    {
                        CollectTypes(arrayType.ElementType);
                    }
                    else if (type is INamedTypeSymbol namedType)
                    {
                        if (namedType.Locations.Any(l => l.IsInSource))
                            targetTypes.Add(namedType);

                        foreach (var argument in namedType.TypeArguments)
                            CollectTypes(argument);
                    }
                }

                CollectTypes(methodSymbol.ReturnType);

                foreach (var target in targetTypes)
                {
                    dependencies.Add(new DependancyInfo
                    {
                        SourceType = sourceSymbol.ToDisplayString(),
                        TargetType = target.ToDisplayString(),
                        DependancyType = "MethodReturnType"
                    });
                }
            }

            return dependencies;
        }

        private IEnumerable<DependancyInfo> AnalyzeLocalVariables(SyntaxNode root, SemanticModel semanticModel)
        {
            var dependencies = new List<DependancyInfo>();

            var localDeclarations = root.DescendantNodes()
                .OfType<LocalDeclarationStatementSyntax>();

            foreach (var localDeclaration in localDeclarations)
            {
                var sourceDeclaration = localDeclaration.Ancestors()
                    .OfType<BaseTypeDeclarationSyntax>()
                    .FirstOrDefault();

                var sourceSymbol = sourceDeclaration is null
                    ? null
                    : semanticModel.GetDeclaredSymbol(sourceDeclaration);

                if (sourceSymbol is null)
                    continue;

                foreach (var variable in localDeclaration.Declaration.Variables)
                {
                    var variableSymbol =
                        semanticModel.GetDeclaredSymbol(variable) as ILocalSymbol;

                    if (variableSymbol is null)
                        continue;

                    var targetTypes = new List<INamedTypeSymbol>();

                    void CollectTypes(ITypeSymbol type)
                    {
                        if (type is IArrayTypeSymbol arrayType)
                        {
                            CollectTypes(arrayType.ElementType);
                        }
                        else if (type is INamedTypeSymbol namedType)
                        {
                            if (namedType.Locations.Any(l => l.IsInSource))
                                targetTypes.Add(namedType);

                            foreach (var argument in namedType.TypeArguments)
                                CollectTypes(argument);
                        }
                    }

                    CollectTypes(variableSymbol.Type);

                    foreach (var target in targetTypes)
                    {
                        dependencies.Add(new DependancyInfo
                        {
                            SourceType = sourceSymbol.ToDisplayString(),
                            TargetType = target.ToDisplayString(),
                            DependancyType = "LocalVariable"
                        });
                    }
                }
            }

            return dependencies;
        }

        private IEnumerable<DependancyInfo> AnalyzeObjectCreations(SyntaxNode root, SemanticModel semanticModel)
        {
            var dependencies = new List<DependancyInfo>();

            var objectCreations = root.DescendantNodes()
                .OfType<ObjectCreationExpressionSyntax>();

            foreach (var objectCreation in objectCreations)
            {
                var sourceDeclaration = objectCreation.Ancestors()
                    .OfType<BaseTypeDeclarationSyntax>()
                    .FirstOrDefault();

                var sourceSymbol = sourceDeclaration is null
                    ? null
                    : semanticModel.GetDeclaredSymbol(sourceDeclaration);

                if (sourceSymbol is null)
                    continue;

                var targetSymbol = semanticModel.GetTypeInfo(objectCreation).Type;

                if (targetSymbol is null)
                    continue;

                var targetTypes = new List<INamedTypeSymbol>();

                void CollectTypes(ITypeSymbol type)
                {
                    if (type is IArrayTypeSymbol arrayType)
                    {
                        CollectTypes(arrayType.ElementType);
                    }
                    else if (type is INamedTypeSymbol namedType)
                    {
                        if (namedType.Locations.Any(l => l.IsInSource))
                            targetTypes.Add(namedType);

                        foreach (var argument in namedType.TypeArguments)
                            CollectTypes(argument);
                    }
                }

                CollectTypes(targetSymbol);

                foreach (var target in targetTypes)
                {
                    dependencies.Add(new DependancyInfo
                    {
                        SourceType = sourceSymbol.ToDisplayString(),
                        TargetType = target.ToDisplayString(),
                        DependancyType = "ObjectCreation"
                    });
                }
            }

            return dependencies;
        }
    }
}
