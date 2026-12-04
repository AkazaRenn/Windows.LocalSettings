using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using AkazaRenn.Windows.LocalSettings.SourceGenerator.Helpers;
using AkazaRenn.Windows.LocalSettings.SourceGenerator.Models;
using System.Collections.Immutable;
using System.Text;

namespace AkazaRenn.Windows.LocalSettings.SourceGenerator;

[Generator(LanguageNames.CSharp)]
public class ObservableSettingGenerator : IIncrementalGenerator
{
    private const string ObservableSettingAttributeFullName =
        "AkazaRenn.Windows.LocalSettings.ObservableSettingAttribute";
    private static readonly string[] NativeSettingTypes =
    {
        "System.Int16",
        "System.UInt16",
        "System.Int32",
        "System.UInt32",
        "System.Int64",
        "System.UInt64",
        "System.Single",
        "System.Double",
        "System.Boolean",
        "System.Char",
        "System.String",
        "System.DateTimeOffset",
        "System.TimeSpan",
        "System.Guid",
        "Windows.Foundation.Point",
        "Windows.Foundation.Size",
        "Windows.Foundation.Rect",
    };

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        Logger.DeleteLog();

        IncrementalValuesProvider<PropertyDeclarationSyntax> propertyDeclarations =
            context.SyntaxProvider
                .CreateSyntaxProvider(IsSyntaxTargetForGeneration, GetSemanticTargetForGeneration)
                .Where(property => property is not null)!;

        IncrementalValueProvider<(Compilation, ImmutableArray<PropertyDeclarationSyntax>)> compilationAndProperties =
            context.CompilationProvider.Combine(propertyDeclarations.Collect());

        context.RegisterSourceOutput(
            compilationAndProperties,
            (sourceContext, source) => Execute(source.Item1, source.Item2, sourceContext));
    }

    private static bool IsSyntaxTargetForGeneration(
        SyntaxNode syntaxNode,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return syntaxNode is PropertyDeclarationSyntax property && property.AttributeLists.Any();
    }

    private static PropertyDeclarationSyntax? GetSemanticTargetForGeneration(
        GeneratorSyntaxContext syntaxContext,
        CancellationToken cancellationToken)
    {
        if (syntaxContext.Node is not PropertyDeclarationSyntax propertyDeclaration)
        {
            return null;
        }

        foreach (AttributeSyntax attribute in propertyDeclaration.AttributeLists.SelectMany(list => list.Attributes))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (syntaxContext.SemanticModel.GetSymbolInfo(attribute).Symbol is IMethodSymbol attributeSymbol &&
                attributeSymbol.ContainingType.ToDisplayString() == ObservableSettingAttributeFullName)
            {
                return propertyDeclaration;
            }
        }

        return null;
    }

    private static void Execute(
        Compilation compilation,
        ImmutableArray<PropertyDeclarationSyntax> properties,
        SourceProductionContext context)
    {
        context.CancellationToken.ThrowIfCancellationRequested();

        INamedTypeSymbol? attributeSymbol =
            compilation.GetTypeByMetadataName(ObservableSettingAttributeFullName);
        if (attributeSymbol is null || properties.IsDefaultOrEmpty)
        {
            return;
        }

        IReadOnlyList<PropertyToGenerate> propertiesToGenerate = properties
            .Distinct()
            .Select(property => PropertyToGenerate.GetFrom(compilation, property))
            .Where(property => property is not null)
            .Cast<PropertyToGenerate>()
            .ToList();

        foreach (IGrouping<INamedTypeSymbol, PropertyToGenerate> group in
                 propertiesToGenerate.GroupBy<PropertyToGenerate, INamedTypeSymbol>(
                     property => property.ParentClass,
                     SymbolEqualityComparer.Default))
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            string? source = GeneratePropertiesClass(group.Key, group, attributeSymbol);
            if (source is null)
            {
                continue;
            }

            string fileName = $"{group.Key.GetFullName()}_LocalSettings.g.cs";
            Logger.Log($"Generating {fileName}:\r\n{source}\r\n");
            context.AddSource(fileName, source);
        }
    }

    private static string? GeneratePropertiesClass(
        INamedTypeSymbol classSymbol,
        IEnumerable<PropertyToGenerate> propertiesToGenerate,
        INamedTypeSymbol attributeSymbol)
    {
        if (!classSymbol.ContainingSymbol.Equals(
                classSymbol.ContainingNamespace,
                SymbolEqualityComparer.Default))
        {
            return null;
        }

        StringBuilder source = new();
        source.AppendLine($$"""
            #nullable enable

            namespace {{classSymbol.ContainingNamespace.ToDisplayString()}}
            {
                partial class {{classSymbol.Name}}
                {
                    private bool initialized;

                    public {{classSymbol.Name}}()
                    {
            """);

        List<PropertyToGenerate> properties = propertiesToGenerate.ToList();
        foreach (PropertyToGenerate property in properties)
        {
            ProcessConstructorProperty(source, property, attributeSymbol);
        }

        source.AppendLine("""
                        initialized = true;
                    }
            """);

        foreach (PropertyToGenerate property in properties)
        {
            ProcessProperty(source, property, attributeSymbol);
        }

        source.AppendLine("""
                }
            }
            """);
        return source.ToString();
    }

    private static void ProcessConstructorProperty(
        StringBuilder source,
        PropertyToGenerate propertyToGenerate,
        INamedTypeSymbol attributeSymbol)
    {
        IPropertySymbol propertySymbol = propertyToGenerate.PropertySymbol;
        string propertyName = propertySymbol.Name;
        string propertyTypeName = propertySymbol.Type.GetFullNameWithGlobalPrefix();
        bool isNullableType = propertySymbol.Type.IsNullableType();
        bool isNativeSettingType = NativeSettingTypes.Contains(
            propertySymbol.Type.GetFullName().TrimEnd('?'));

        AttributeData? attributeData = propertySymbol
            .GetAttributes()
            .SingleOrDefault(attribute =>
                attribute.AttributeClass is INamedTypeSymbol attributeClass &&
                attributeClass.Equals(attributeSymbol, SymbolEqualityComparer.Default));

        string settingKey = propertyName;
        string getMethod =
            (isNativeSettingType ? "GetNativeSetting" : "GetJsonSetting") +
            (isNullableType ? "Nullable" : string.Empty);

        source.AppendLine($$"""
                        {{propertyName}} = global::AkazaRenn.Windows.LocalSettings.Internal.SettingsManager.{{getMethod}}(
                            "{{settingKey}}",
                            {{propertyName}});
            """);
    }

    private static void ProcessProperty(
        StringBuilder source,
        PropertyToGenerate propertyToGenerate,
        INamedTypeSymbol attributeSymbol)
    {
        IPropertySymbol propertySymbol = propertyToGenerate.PropertySymbol;
        string propertyName = propertySymbol.Name;
        string escapedPropertyName = "@" + propertyName;
        string propertyTypeName = propertySymbol.Type.GetFullNameWithGlobalPrefix();
        bool isNativeSettingType = NativeSettingTypes.Contains(
            propertySymbol.Type.GetFullName().TrimEnd('?'));

        AttributeData? attributeData = propertySymbol
            .GetAttributes()
            .SingleOrDefault(attribute =>
                attribute.AttributeClass is INamedTypeSymbol attributeClass &&
                attributeClass.Equals(attributeSymbol, SymbolEqualityComparer.Default));

        bool raiseEvent =
            attributeData?.ConstructorArguments.ElementAtOrDefault(0).Value as bool? ?? true;

        string settingKey = propertyName;
        string setMethod = isNativeSettingType ? "SetNativeSetting" : "SetJsonSetting";

        source.AppendLineIf(
            raiseEvent,
            $$"""
                    /// <summary>
                    /// Fired when the value of <see cref="{{propertyName}}"/> changes.
                    /// </summary>
                    public event global::System.EventHandler<global::AkazaRenn.Windows.LocalSettings.SettingValueChangedEventArgs<{{propertyTypeName}}>>? {{propertyName}}Changed;

            """);

        source.AppendLineIf(
            !string.IsNullOrEmpty(propertyToGenerate.CommentsAndDocuments),
            propertyToGenerate.CommentsAndDocuments?.Indent(8));

        source.AppendLine($$"""
                    {{GetAccessibility(propertySymbol.DeclaredAccessibility)}} partial {{propertyTypeName}} {{escapedPropertyName}}
                    {
                        get
                        {
                            return field;
                        }
                        set
                        {
                            if (!global::System.Collections.Generic.EqualityComparer<{{propertyTypeName}}>.Default.Equals(field, value))
                            {
                                {{propertyTypeName}} oldValue = field;
                                field = value;
                                if (initialized)
                                {
                                    global::AkazaRenn.Windows.LocalSettings.Internal.SettingsManager.{{setMethod}}(
                                        "{{settingKey}}",
                                        value);
            """);

        source.AppendLineIf(
            raiseEvent,
            $$"""
                                    {{propertyName}}Changed?.Invoke(
                                        this,
                                        new global::AkazaRenn.Windows.LocalSettings.SettingValueChangedEventArgs<{{propertyTypeName}}>(
                                            oldValue,
                                            value));
            """);

        source.AppendLine("""
                                }
                            }
                        }
                    }

            """);
    }

    private static string GetAccessibility(Accessibility accessibility) => accessibility switch
    {
        Accessibility.Public => "public",
        Accessibility.Internal => "internal",
        Accessibility.Private => "private",
        Accessibility.Protected => "protected",
        Accessibility.ProtectedOrInternal => "protected internal",
        Accessibility.ProtectedAndInternal => "private protected",
        _ => string.Empty,
    };
}
