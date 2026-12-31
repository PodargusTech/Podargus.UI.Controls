using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Podargus.UI.Analyzers;

/// <summary>
/// Base class for Podargus UI analyzers providing common utilities.
/// </summary>
internal static class PodargusUIHelpers
{
    public const string PodargusNamespace = "Podargus.UI.WinForms";
    public const string ModernButtonType = "ModernButton";
    public const string ModernToggleType = "ModernToggle";
    public const string ModernProgressRingType = "ModernProgressRing";
    public const string ModernTextBoxType = "ModernTextBox";
    public const string ModernTabControlType = "ModernTabControl";
    public const string ModernTrackBarType = "ModernTrackBar";
    public const string ModernComboBoxType = "ModernComboBox";
    public const string ModernDataGridViewType = "ModernDataGridView";

    public static readonly string[] ControlTypes =
    {
        ModernButtonType,
        ModernToggleType,
        ModernProgressRingType,
        ModernTextBoxType,
        ModernTabControlType,
        ModernTrackBarType,
        ModernComboBoxType,
        ModernDataGridViewType
    };

    public static bool IsPodargusControlType(ITypeSymbol type)
    {
        if (type == null) return false;
        var fullName = type.ToDisplayString();
        return fullName.StartsWith(PodargusNamespace + ".");
    }

    public static bool HasThemeProperty(ITypeSymbol type)
    {
        return type.GetMembers("Theme").Any(m => m.Kind == SymbolKind.Property);
    }

    public static bool HasStyleProperty(ITypeSymbol type)
    {
        return type.GetMembers("Style").Any(m => m.Kind == SymbolKind.Property);
    }
}

/// <summary>
/// POD001: Podargus UI controls should have Theme property set explicitly
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class ThemeAssignmentAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "POD001";

    private static readonly LocalizableString Title = "Podargus control missing explicit Theme assignment";
    private static readonly LocalizableString MessageFormat = "Podargus control '{0}' should have explicit Theme property set (Dark or Light)";
    private static readonly LocalizableString Description = "All Podargus UI controls should have their Theme property explicitly set to avoid inconsistent appearance across the application.";
    private const string Category = "Usage";

    private static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
        DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true,
        description: Description, helpLinkUri: "https://github.com/PodargusTech/Podargus.UI.Controls/wiki/POD001");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeObjectCreation, SyntaxKind.ObjectCreationExpression);
    }

    private void AnalyzeObjectCreation(SyntaxNodeAnalysisContext context)
    {
        var creation = (ObjectCreationExpressionSyntax)context.Node;
        var type = creation.Type;
        if (type == null) return;

        var typeSymbol = context.SemanticModel.GetSymbolInfo(type).Symbol as INamedTypeSymbol;
        if (typeSymbol == null || !PodargusUIHelpers.IsPodargusControlType(typeSymbol)) return;

        // Check if Theme property is set in object initializer
        var initializer = creation.Initializer;
        if (initializer == null)
        {
            var diagnostic = Diagnostic.Create(Rule, creation.GetLocation(), typeSymbol.Name);
            context.ReportDiagnostic(diagnostic);
            return;
        }

        var themeAssigned = initializer.Expressions.Any(e =>
            e is AssignmentExpressionSyntax assignment &&
            assignment.Left is IdentifierNameSyntax id &&
            id.Identifier.ValueText == "Theme");

        if (!themeAssigned)
        {
            var diagnostic = Diagnostic.Create(Rule, creation.GetLocation(), typeSymbol.Name);
            context.ReportDiagnostic(diagnostic);
        }
    }
}

/// <summary>
/// POD002: Podargus UI controls should have Style property set explicitly
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class StyleAssignmentAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "POD002";

    private static readonly LocalizableString Title = "Podargus control missing explicit Style assignment";
    private static readonly LocalizableString MessageFormat = "Podargus control '{0}' should have explicit Style property set";
    private static readonly LocalizableString Description = "All Podargus UI controls should have their Style property explicitly set for consistent visual design.";
    private const string Category = "Usage";

    private static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
        DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true,
        description: Description, helpLinkUri: "https://github.com/PodargusTech/Podargus.UI.Controls/wiki/POD002");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeObjectCreation, SyntaxKind.ObjectCreationExpression);
    }

    private void AnalyzeObjectCreation(SyntaxNodeAnalysisContext context)
    {
        var creation = (ObjectCreationExpressionSyntax)context.Node;
        var type = creation.Type;
        if (type == null) return;

        var typeSymbol = context.SemanticModel.GetSymbolInfo(type).Symbol as INamedTypeSymbol;
        if (typeSymbol == null || !PodargusUIHelpers.IsPodargusControlType(typeSymbol)) return;

        var initializer = creation.Initializer;
        if (initializer == null)
        {
            var diagnostic = Diagnostic.Create(Rule, creation.GetLocation(), typeSymbol.Name);
            context.ReportDiagnostic(diagnostic);
            return;
        }

        var styleAssigned = initializer.Expressions.Any(e =>
            e is AssignmentExpressionSyntax assignment &&
            assignment.Left is IdentifierNameSyntax id &&
            id.Identifier.ValueText == "Style");

        if (!styleAssigned)
        {
            var diagnostic = Diagnostic.Create(Rule, creation.GetLocation(), typeSymbol.Name);
            context.ReportDiagnostic(diagnostic);
        }
    }
}

/// <summary>
/// POD003: Custom Style requires all custom color properties to be set
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class CustomStyleRequiresColorsAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "POD003";

    private static readonly LocalizableString Title = "Custom Style requires explicit color overrides";
    private static readonly LocalizableString MessageFormat = "Control '{0}' uses Style=Custom but is missing custom color property assignments";
    private static readonly LocalizableString Description = "When using Style=Custom, all custom color properties (CustomBorderColor, CustomBackColor, etc.) should be explicitly set.";
    private const string Category = "Usage";

    private static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
        DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true,
        description: Description, helpLinkUri: "https://github.com/PodargusTech/Podargus.UI.Controls/wiki/POD003");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeObjectCreation, SyntaxKind.ObjectCreationExpression);
    }

    private void AnalyzeObjectCreation(SyntaxNodeAnalysisContext context)
    {
        var creation = (ObjectCreationExpressionSyntax)context.Node;
        var type = creation.Type;
        if (type == null) return;

        var typeSymbol = context.SemanticModel.GetSymbolInfo(type).Symbol as INamedTypeSymbol;
        if (typeSymbol == null || !PodargusUIHelpers.IsPodargusControlType(typeSymbol)) return;

        var initializer = creation.Initializer;
        if (initializer == null) return;

        // Check if Style=Custom is assigned
        var styleAssignment = initializer.Expressions.FirstOrDefault(e =>
            e is AssignmentExpressionSyntax assignment &&
            assignment.Left is IdentifierNameSyntax id &&
            id.Identifier.ValueText == "Style" &&
            assignment.Right is MemberAccessExpressionSyntax member &&
            member.Name.Identifier.ValueText == "Custom");

        if (styleAssignment == null) return; // Not using Custom style

        // Check for custom color properties
        var customColorProperties = new[]
        {
            "CustomBorderColor", "CustomBackColor", "CustomHoverColor",
            "CustomSelectedColor", "CustomTextColor", "CustomDisabledColor",
            "CustomArrowColor", "CustomOnColor", "CustomOffColor",
            "CustomThumbColor", "CustomTrackerGradientStart", "CustomTrackerGradientEnd",
            "CustomTrackEmptyColor", "CustomMinMaxTextColor", "CustomValueTextColor"
        };

        var hasAnyCustomColor = initializer.Expressions.Any(e =>
            e is AssignmentExpressionSyntax assignment &&
            assignment.Left is IdentifierNameSyntax id &&
            customColorProperties.Contains(id.Identifier.ValueText));

        if (!hasAnyCustomColor)
        {
            var diagnostic = Diagnostic.Create(Rule, creation.GetLocation(), typeSymbol.Name);
            context.ReportDiagnostic(diagnostic);
        }
    }
}

/// <summary>
/// POD004: Podargus controls should not be used without nullable context
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class NullableContextAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "POD004";

    private static readonly LocalizableString Title = "Podargus control used without nullable context";
    private static readonly LocalizableString MessageFormat = "File containing Podargus control '{0}' should have nullable reference types enabled";
    private static readonly LocalizableString Description = "Podargus UI libraries require nullable reference types to be enabled for proper null-safety guarantees.";
    private const string Category = "Usage";

    private static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
        DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Info, isEnabledByDefault: true,
        description: Description, helpLinkUri: "https://github.com/PodargusTech/Podargus.UI.Controls/wiki/POD004");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeObjectCreation, SyntaxKind.ObjectCreationExpression);
    }

    private void AnalyzeObjectCreation(SyntaxNodeAnalysisContext context)
    {
        var creation = (ObjectCreationExpressionSyntax)context.Node;
        var type = creation.Type;
        if (type == null) return;

        var typeSymbol = context.SemanticModel.GetSymbolInfo(type).Symbol as INamedTypeSymbol;
        if (typeSymbol == null || !PodargusUIHelpers.IsPodargusControlType(typeSymbol)) return;

        // Check if the syntax tree has nullable context enabled (check for #nullable disable)
        var nullableDirective = creation.SyntaxTree.GetRoot().DescendantTrivia()
            .FirstOrDefault(t => t.IsKind(SyntaxKind.NullableDirectiveTrivia) &&
                t.GetStructure() is NullableDirectiveTriviaSyntax directive &&
                directive.SettingToken.ValueText == "disable");

        if (nullableDirective != default)
        {
            var diagnostic = Diagnostic.Create(Rule, creation.GetLocation(), typeSymbol.Name);
            context.ReportDiagnostic(diagnostic);
        }
    }
}

/// <summary>
/// POD005: Suggest using ThemeManager for global theme management
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class ThemeManagerSuggestionAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "POD005";

    private static readonly LocalizableString Title = "Consider using ThemeManager for global theme management";
    private static readonly LocalizableString MessageFormat = "Multiple Podargus controls set Theme individually; consider using ThemeManager.Instance.CurrentMode for global theme switching";
    private static readonly LocalizableString Description = "Instead of setting Theme on each control individually, use ThemeManager for centralized theme management with automatic propagation.";
    private const string Category = "Design";

    private static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
        DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Info, isEnabledByDefault: true,
        description: Description, helpLinkUri: "https://github.com/PodargusTech/Podargus.UI.Controls/wiki/POD005",
        customTags: new[] { WellKnownDiagnosticTags.CompilationEnd });

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(startContext =>
        {
            var state = new ControlUsageState();
            startContext.RegisterSyntaxNodeAction(
                ctx => AnalyzeObjectCreation(ctx, state),
                SyntaxKind.ObjectCreationExpression);
            startContext.RegisterCompilationEndAction(endContext => AnalyzeCompilation(endContext, state));
        });
    }

    private void AnalyzeObjectCreation(SyntaxNodeAnalysisContext context, ControlUsageState state)
    {
        var creation = (ObjectCreationExpressionSyntax)context.Node;
        var typeSymbol = context.SemanticModel.GetSymbolInfo(creation.Type).Symbol as INamedTypeSymbol;
        if (typeSymbol != null && PodargusUIHelpers.IsPodargusControlType(typeSymbol))
        {
            System.Threading.Interlocked.Increment(ref state.ControlCount);
        }
    }

    private void AnalyzeCompilation(CompilationAnalysisContext context, ControlUsageState state)
    {
        if (state.ControlCount > 3)
        {
            var firstTree = context.Compilation.SyntaxTrees.FirstOrDefault();
            if (firstTree != null)
            {
                var diagnostic = Diagnostic.Create(Rule, Location.Create(firstTree, new Microsoft.CodeAnalysis.Text.TextSpan(0, 1)));
                context.ReportDiagnostic(diagnostic);
            }
        }
    }

    private sealed class ControlUsageState
    {
        public int ControlCount;
    }
}
