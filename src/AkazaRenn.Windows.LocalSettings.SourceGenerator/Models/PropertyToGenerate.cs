using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AkazaRenn.Windows.LocalSettings.SourceGenerator.Models;

public sealed class PropertyToGenerate
{
    public IPropertySymbol PropertySymbol { get; }
    public INamedTypeSymbol ParentClass { get; }
    public string? CommentsAndDocuments { get; }

    private PropertyToGenerate(
        IPropertySymbol propertySymbol,
        string? commentsAndDocuments)
    {
        PropertySymbol = propertySymbol;
        ParentClass = propertySymbol.ContainingType;
        CommentsAndDocuments = commentsAndDocuments;
    }

    public static PropertyToGenerate? GetFrom(
        Compilation compilation,
        PropertyDeclarationSyntax propertyDeclaration)
    {
        SemanticModel semanticModel = compilation.GetSemanticModel(propertyDeclaration.SyntaxTree);
        if (semanticModel.GetDeclaredSymbol(propertyDeclaration) is not IPropertySymbol propertySymbol)
        {
            return null;
        }

        return new(
            propertySymbol,
            GetCommentsAndDocuments(propertyDeclaration));
    }

    private static string? GetCommentsAndDocuments(PropertyDeclarationSyntax propertyDeclaration)
    {
        SyntaxKind[] commentKinds =
        {
            SyntaxKind.SingleLineCommentTrivia,
            SyntaxKind.MultiLineCommentTrivia,
            SyntaxKind.SingleLineDocumentationCommentTrivia,
            SyntaxKind.MultiLineDocumentationCommentTrivia,
        };

        string commentsAndDocuments = string.Join(
            "\r\n",
            propertyDeclaration
                .DescendantTrivia()
                .Where(trivia => commentKinds.Any(kind => trivia.IsKind(kind)))
                .Select(trivia => trivia.ToFullString())
                .Where(text => !string.IsNullOrWhiteSpace(text)));

        return string.IsNullOrWhiteSpace(commentsAndDocuments) ? null : commentsAndDocuments;
    }
}
