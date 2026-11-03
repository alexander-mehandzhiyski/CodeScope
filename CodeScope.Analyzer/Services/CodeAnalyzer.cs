using CodeScope.Analyzer.Abstractions;
using CodeScope.Analyzer.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeScope.Analyzer.Services
{
    public class CodeAnalyzer : ICodeAnalyzer
    {
        private readonly DependancyAnalyzer dependencyAnalyzer = new();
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
                            }),
                            Attributes = GetAttributes(m.AttributeLists, semanticModel),
                            GenericParameters = GetGenericParameters(m.TypeParameterList, semanticModel)
                                .ToList()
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

                            Accessibility = GetPropertyAccessibility(p),
                            Attributes = GetAttributes(p.AttributeLists, semanticModel),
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

                            Accessibility = GetFieldAccessibility(f),
                            Attributes = GetAttributes(f.AttributeLists, semanticModel),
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
                            }),
                            Attributes = GetAttributes(ctor.AttributeLists, semanticModel),
                        }),
                        Attributes = GetAttributes(c.AttributeLists, semanticModel),
                        GenericParameters = GetGenericParameters(c.TypeParameterList, semanticModel),
                        Indexers = GetIndexers(c.Members
                            .OfType<IndexerDeclarationSyntax>()
                            .ToList(), semanticModel)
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
                            }),
                            GenericParameters = GetGenericParameters(i.TypeParameterList, semanticModel)
                                .ToList()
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
                        }),
                        Attributes = GetAttributes(i.AttributeLists, semanticModel),
                        GenericParameters = GetGenericParameters(i.TypeParameterList, semanticModel),
                        Indexers = GetIndexers(i.Members.OfType<IndexerDeclarationSyntax>().ToList(), semanticModel)
                            .ToList()
                    };
                });

            var delegates = root.DescendantNodes()
                .OfType<DelegateDeclarationSyntax>()
                .Select(d =>
                {
                    var symbol = semanticModel.GetDeclaredSymbol(d);
                    var invokeMethod = symbol?.DelegateInvokeMethod;

                    return new DelegateInfo
                    {
                        Name = d.Identifier.Text,
                        
                        ReturnType = invokeMethod?.ReturnType.ToDisplayString() ?? d.ReturnType.ToString(),

                        Accessibility = symbol?.DeclaredAccessibility.ToString().ToLowerInvariant() ?? "notapplicable",

                        Parameters = invokeMethod?.Parameters
                            .Select(p => new ParameterInfo
                            {
                                Name = p.Name,
                                Type = p.Type.ToDisplayString()
                            }) 
                            ?? Enumerable.Empty<ParameterInfo>(),
                        GenericParameters = d.TypeParameterList?.Parameters
                            .Select(p => p.Identifier.Text)
                            .ToList()
                            ?? new List<string>()
                    };
                })
                .ToList();

            var extensionMethods = root.DescendantNodes()
                .OfType<MethodDeclarationSyntax>()
                .Where(m =>
                    m.Modifiers.Any(SyntaxKind.StaticKeyword) &&
                    m.ParameterList.Parameters.FirstOrDefault()?
                        .Modifiers.Any(SyntaxKind.ThisKeyword) == true)
                .Select(m =>
                {
                    var symbol = semanticModel.GetDeclaredSymbol(m);
                    var firstParameter = symbol?.Parameters.FirstOrDefault();

                    return new ExtensionMethodInfo
                    {
                        Name = m.Identifier.Text,

                        DeclaringType = symbol?.ContainingType.ToDisplayString()
                            ?? string.Empty,

                        ExtendedType = firstParameter?.Type.ToDisplayString()
                            ?? m.ParameterList.Parameters.First().Type?.ToString()
                            ?? string.Empty,

                        ReturnType = symbol?.ReturnType.ToDisplayString()
                            ?? m.ReturnType.ToString(),

                        Accessibility = symbol?.DeclaredAccessibility
                            .ToString()
                            .ToLowerInvariant() ?? "notapplicable",

                        Parameters = symbol?.Parameters
                            .Skip(1)
                            .Select(p => new ParameterInfo
                            {
                                Name = p.Name,
                                Type = p.Type.ToDisplayString()
                            }) ?? Enumerable.Empty<ParameterInfo>(),
                    };
                })
                .ToList();

            var nestedTypes = root.DescendantNodes()
                .Where(n => n.Parent is TypeDeclarationSyntax
                    or EnumDeclarationSyntax)
                .Where(n => n is TypeDeclarationSyntax
                    or EnumDeclarationSyntax)
                .Select(n =>
                {
                    var symbol = semanticModel.GetDeclaredSymbol(n);
                    return new NestedTypeInfo
                    {
                        Name = symbol?.Name ?? string.Empty,

                        DeclaringType = symbol?.ContainingType?.ToDisplayString()
                            ?? string.Empty,

                        TypeKind = n switch
                        {
                            RecordDeclarationSyntax => "Record",
                            ClassDeclarationSyntax => "Class",
                            StructDeclarationSyntax => "Struct",
                            InterfaceDeclarationSyntax => "Interface",
                            EnumDeclarationSyntax => "Enum",
                            _ => string.Empty
                        },

                        Accessibility = symbol?.DeclaredAccessibility
                            .ToString()
                            .ToLowerInvariant() ?? "notapplicable"
                    };
                })
                .ToList();

            var asyncMethods = root.DescendantNodes()
                .OfType<MethodDeclarationSyntax>()
                .Where(m => m.Modifiers.Any(SyntaxKind.AsyncKeyword))
                .Select(m =>
                {
                    var symbol = semanticModel.GetDeclaredSymbol(m);

                    var awaitedExpressions = m.DescendantNodes()
                        .OfType<AwaitExpressionSyntax>()
                        .Where(a => !a.Ancestors()
                            .TakeWhile(n => n != m)
                            .Any(n => n is LambdaExpressionSyntax
                                or AnonymousMethodExpressionSyntax
                                or LocalFunctionStatementSyntax))
                        .Select(a => a.Expression.ToString())
                        .ToList();

                    return new AsyncMethodInfo
                    {
                        Name = m.Identifier.Text,

                        DeclaringType = symbol?.ContainingType.ToDisplayString() ?? string.Empty,

                        ReturnType = symbol?.ReturnType.ToDisplayString() ?? m.ReturnType.ToString(),

                        Accessibility = symbol?.DeclaredAccessibility
                            .ToString()
                            .ToLowerInvariant() ?? "notapplicable",

                        AwaitCount = awaitedExpressions.Count(),

                        AwaitedExpressions = awaitedExpressions
                    };
                })
                .ToList();

            var enums = root.DescendantNodes()
                .OfType<EnumDeclarationSyntax>()
                .Select(e =>
                {
                    var symbol = semanticModel.GetDeclaredSymbol(e);

                    return new EnumInfo
                    {
                        Name = e.Identifier.Text,

                        FullName = symbol?.ToDisplayString()
                            ?? e.Identifier.Text,

                        Namespace = string.Join(".",
                            e.Ancestors()
                                .OfType<BaseNamespaceDeclarationSyntax>()
                                .Reverse()
                                .Select(ns => ns.Name.ToString())),

                        Members = e.Members
                        .Select(m =>
                        {
                            var memberSymbol = semanticModel.GetDeclaredSymbol(m);

                            return new EnumMemberInfo
                            {
                                Name = m.Identifier.Text,

                                Value = memberSymbol?.ConstantValue?.ToString()
                                    ?? string.Empty,
                                Attributes = GetAttributes(m.AttributeLists, semanticModel)
                            };
                        })
                        .ToList(),
                        Attributes = GetAttributes(e.AttributeLists, semanticModel),
                    };
                });

            var structs = root.DescendantNodes()
                .OfType<StructDeclarationSyntax>()
                .Select(s =>
                {
                    var symbol = semanticModel.GetDeclaredSymbol(s);

                    return new StructInfo
                    {
                        Name = s.Identifier.Text,

                        FullName = symbol?.ToDisplayString()
                            ?? s.Identifier.Text,

                        Namespace = string.Join(".",
                            s.Ancestors()
                                .OfType<BaseNamespaceDeclarationSyntax>()
                                .Reverse()
                                .Select(ns => ns.Name.ToString())),

                        Methods = s.Members
                            .OfType<MethodDeclarationSyntax>()
                            .Select(m => new MethodInfo
                            {
                                Name = m.Identifier.Text,

                                ReturnType = semanticModel.GetTypeInfo(m.ReturnType)
                                    .Type?.ToDisplayString()
                                    ?? m.ReturnType.ToString(),

                                Accessibility = GetAccessibility(m),

                                Parameters = m.ParameterList.Parameters
                                    .Select(p => new ParameterInfo
                                    {
                                        Name = p.Identifier.Text,

                                        Type = semanticModel.GetTypeInfo(p.Type!)
                                            .Type?.ToDisplayString()
                                            ?? p.Type!.ToString()
                                    }),
                                GenericParameters = GetGenericParameters(m.TypeParameterList, semanticModel)
                                    .ToList()
                            })
                            .ToList(),

                                Properties = s.Members
                                    .OfType<PropertyDeclarationSyntax>()
                                    .Select(p => new PropertyInfo
                                    {
                                        Name = p.Identifier.Text,

                                        Type = semanticModel.GetTypeInfo(p.Type)
                                            .Type?.ToDisplayString()
                                            ?? p.Type.ToString(),

                                        Accessibility = GetPropertyAccessibility(p)
                                    })
                                    .ToList(),

                                Fields = s.Members
                                    .OfType<FieldDeclarationSyntax>()
                                    .SelectMany(f => f.Declaration.Variables.Select(v =>
                                        new FieldInfo
                                        {
                                            Name = v.Identifier.Text,

                                            Type = semanticModel.GetTypeInfo(f.Declaration.Type)
                                                .Type?.ToDisplayString()
                                                ?? f.Declaration.Type.ToString(),

                                            Accessibility = GetFieldAccessibility(f)
                                        }))
                                    .ToList(),

                                Constructors = s.Members
                                    .OfType<ConstructorDeclarationSyntax>()
                                    .Select(ctor => new ConstructorInfo
                                    {
                                        Name = ctor.Identifier.Text,

                                        Accessability = GetConstructorAccessibility(ctor),

                                        Parameters = ctor.ParameterList.Parameters
                                            .Select(p => new ParameterInfo
                                            {
                                                Name = p.Identifier.Text,

                                                Type = semanticModel.GetTypeInfo(p.Type!)
                                                    .Type?.ToDisplayString()
                                                    ?? p.Type!.ToString()
                                            })
                                            .ToList()
                                    })
                                    .ToList(),
                        Attributes = GetAttributes(s.AttributeLists, semanticModel),
                        GenericParameters = GetGenericParameters(s.TypeParameterList, semanticModel),
                        Indexers = GetIndexers(s.Members
                            .OfType<IndexerDeclarationSyntax>()
                            .ToList(), semanticModel)
                            .ToList()
                    };
                })
                .ToList();

            var records = root.DescendantNodes()
                .OfType<RecordDeclarationSyntax>()
                .Select(r =>
                {
                    var symbol = semanticModel.GetDeclaredSymbol(r);

                    return new RecordInfo
                    {
                        Name = r.Identifier.Text,

                        FullName = symbol?.ToDisplayString()
                            ?? r.Identifier.Text,

                        Namespace = string.Join(".",
                            r.Ancestors()
                                .OfType<BaseNamespaceDeclarationSyntax>()
                                .Reverse()
                                .Select(ns => ns.Name.ToString())),

                        IsStruct = symbol?.IsValueType ?? false,

                        Methods = r.Members
                            .OfType<MethodDeclarationSyntax>()
                            .Select(m => new MethodInfo
                            {
                                Name = m.Identifier.Text,

                                ReturnType = semanticModel.GetTypeInfo(m.ReturnType)
                                    .Type?.ToDisplayString()
                                    ?? m.ReturnType.ToString(),

                                Accessibility = GetAccessibility(m),

                                Parameters = m.ParameterList.Parameters
                                    .Select(p => new ParameterInfo
                                    {
                                        Name = p.Identifier.Text,

                                        Type = semanticModel.GetTypeInfo(p.Type!)
                                            .Type?.ToDisplayString()
                                            ?? p.Type!.ToString()
                                    }),

                                GenericParameters = GetGenericParameters(m.TypeParameterList, semanticModel)
                                    .ToList()
                            })
                            .ToList(),

                        Properties = (r.ParameterList is null
                            ? Enumerable.Empty<PropertyInfo>()
                            : r.ParameterList.Parameters
                                .Where(p => !r.Members
                                    .OfType<PropertyDeclarationSyntax>()
                                    .Any(property => property.Identifier.Text == p.Identifier.Text))
                                .Select(p => new PropertyInfo
                                {
                                    Name = p.Identifier.Text,

                                    Type = semanticModel.GetTypeInfo(p.Type!)
                                        .Type?.ToDisplayString()
                                        ?? p.Type!.ToString(),

                                    Accessibility = "public"
                                }))
                            .Concat(
                                r.Members
                                    .OfType<PropertyDeclarationSyntax>()
                                    .Select(p => new PropertyInfo
                                    {
                                        Name = p.Identifier.Text,

                                        Type = semanticModel.GetTypeInfo(p.Type)
                                            .Type?.ToDisplayString()
                                            ?? p.Type.ToString(),

                                        Accessibility = GetPropertyAccessibility(p)
                                    })
                            )
                            .ToList(),

                        Fields = r.Members
                            .OfType<FieldDeclarationSyntax>()
                            .SelectMany(f => f.Declaration.Variables.Select(v =>
                                new FieldInfo
                                {
                                    Name = v.Identifier.Text,

                                    Type = semanticModel.GetTypeInfo(f.Declaration.Type)
                                        .Type?.ToDisplayString()
                                        ?? f.Declaration.Type.ToString(),

                                    Accessibility = GetFieldAccessibility(f)
                                }))
                            .ToList(),

                        Constructors = r.Members
                            .OfType<ConstructorDeclarationSyntax>()
                            .Select(ctor => new ConstructorInfo
                            {
                                Name = ctor.Identifier.Text,

                                Accessability = GetConstructorAccessibility(ctor),

                                Parameters = ctor.ParameterList.Parameters
                                    .Select(p => new ParameterInfo
                                    {
                                        Name = p.Identifier.Text,

                                        Type = semanticModel.GetTypeInfo(p.Type!)
                                            .Type?.ToDisplayString()
                                            ?? p.Type!.ToString()
                                    })
                                    .ToList()
                            })
                            .ToList(),
                        Attributes = GetAttributes(r.AttributeLists, semanticModel),
                        GenericParameters = GetGenericParameters(r.TypeParameterList, semanticModel),
                        Indexers = GetIndexers(r.Members
                            .OfType<IndexerDeclarationSyntax>()
                            .ToList(), semanticModel)
                            .ToList()
                    };
                })
                .ToList();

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

            var dependacies = dependencyAnalyzer.Analyze(root, semanticModel);

            return new CodeAnalysisResult
            { 
                Classes = classes, 
                Interfaces = interfaces, 
                Relationships = relationships, 
                Enums = enums,
                Structs = structs,
                Records = records,
                Dependancies = dependacies,
                Delegates = delegates,
                ExtensionMethods = extensionMethods,
                NestedTypes = nestedTypes,
                AsyncMethods = asyncMethods
            };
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

        private static IEnumerable<AttributeInfo> GetAttributes(SyntaxList<AttributeListSyntax> attributes, SemanticModel semanticModel)
        {
            return attributes
                .SelectMany(list => list.Attributes)
                .Select(attribute =>
                {
                    var symbol = semanticModel.GetSymbolInfo(attribute).Symbol;

                    return new AttributeInfo
                    {
                        Name = symbol?.ContainingType.ToDisplayString()
                            ?? attribute.Name.ToString(),

                        Arguments = attribute.ArgumentList?.Arguments
                            .Select(argument =>
                                argument.Expression.ToString())
                            .ToList()
                            ?? new List<string>()
                    };
                })
                .ToList();
        }

        private static IEnumerable<GenericParameterInfo> GetGenericParameters(TypeParameterListSyntax? parameterList,SemanticModel semanticModel)
        {
            if (parameterList is null)
            {
                return Enumerable.Empty<GenericParameterInfo>();
            }

            return parameterList.Parameters
                .Select(parameter =>
                {
                    var symbol = semanticModel.GetDeclaredSymbol(parameter);

                    var constraints = new List<string>();

                    var constraintClause = parameter.Parent?.Parent
                        is TypeDeclarationSyntax declaration
                            ? declaration.ConstraintClauses.FirstOrDefault(
                                clause => clause.Name.Identifier.Text == parameter.Identifier.Text)
                            : null;

                    if (constraintClause is not null)
                    {
                        foreach (var constraint in constraintClause.Constraints)
                        {
                            if (constraint is TypeConstraintSyntax typeConstraint)
                            {
                                var typeSymbol = semanticModel
                                    .GetTypeInfo(typeConstraint.Type).Type;

                                constraints.Add(
                                    typeSymbol?.ToDisplayString()
                                    ?? typeConstraint.Type.ToString());
                            }
                            else
                            {
                                constraints.Add(constraint.ToString());
                            }
                        }
                    }

                    return new GenericParameterInfo
                    {
                        Name = parameter.Identifier.Text,
                        Constraints = constraints
                    };
                })
                .ToList();
        }

        private static IEnumerable<string> GetSyntaxConstraints(TypeParameterSyntax parameter)
        {
            return parameter.Parent?.Parent is TypeDeclarationSyntax declaration
                ? declaration.ConstraintClauses
                    .Where(clause => clause.Name.Identifier.Text == parameter.Identifier.Text)
                    .SelectMany(clause => clause.Constraints)
                    .Select(constraint => constraint.ToString())
                    .ToList()
                : Enumerable.Empty<string>();
        }

        private static IEnumerable<IndexerInfo> GetIndexers(IEnumerable<IndexerDeclarationSyntax> indexers, SemanticModel semanticModel)
        {
            return indexers
                .Select(indexer => new IndexerInfo
                {
                    Name = indexer.ThisKeyword.Text,

                    Type = semanticModel.GetTypeInfo(indexer.Type)
                        .Type?.ToDisplayString()
                        ?? indexer.Type.ToString(),

                    Accessibility = GetIndexerAccessibility(indexer),

                    Parameters = indexer.ParameterList.Parameters
                        .Select(p => new ParameterInfo
                        {
                            Name = p.Identifier.Text,

                            Type = semanticModel.GetTypeInfo(p.Type!)
                                .Type?.ToDisplayString()
                                ?? p.Type!.ToString()
                        })
                        .ToList(),

                    HasGetter = indexer.AccessorList?.Accessors
                        .Any(a => a.IsKind(SyntaxKind.GetAccessorDeclaration))
                        ?? false,

                    HasSetter = indexer.AccessorList?.Accessors
                        .Any(a =>
                            a.IsKind(SyntaxKind.SetAccessorDeclaration) ||
                            a.IsKind(SyntaxKind.InitAccessorDeclaration))
                        ?? false,

                    Attributes = GetAttributes(
                        indexer.AttributeLists,
                        semanticModel)
                })
                .ToList();
        }

        private static string GetIndexerAccessibility(IndexerDeclarationSyntax indexer)
        {
            var modifier = indexer.Modifiers.FirstOrDefault(m =>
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
