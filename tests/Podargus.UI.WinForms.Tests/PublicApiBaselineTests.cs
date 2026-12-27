using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Podargus.UI.WinForms.Core.Theming;
using Podargus.UI.WinForms.DataGridView;
using Podargus.UI.WinForms.ImageViewer;
using Podargus.UI.WinForms.Toggle;
using Xunit;

namespace Podargus.UI.WinForms.Tests;

public class PublicApiBaselineTests
{
    private const string BaselineFileName = "PublicApiBaseline.txt";
    private const string UpdateEnvironmentVariable = "PODARGUS_UPDATE_API_BASELINE";

    [Fact]
    public void PublicApi_MatchesApprovedBaseline()
    {
        var moduleAssemblies = new[]
        {
            typeof(ThemeTokenResolver).Assembly,
            typeof(ModernToggle).Assembly,
            typeof(ModernDataGridView).Assembly,
            typeof(AdvancedImageViewer).Assembly
        };
        var snapshot = BuildSnapshot(moduleAssemblies);
        var baselinePath = GetBaselinePath();

        if (Environment.GetEnvironmentVariable(UpdateEnvironmentVariable) == "1")
        {
            File.WriteAllText(baselinePath, snapshot);
            return;
        }

        Assert.True(File.Exists(baselinePath), $"Public API baseline not found at {baselinePath}.");
        var expected = Normalize(File.ReadAllText(baselinePath));
        var actual = Normalize(snapshot);
        if (!string.Equals(expected, actual, StringComparison.Ordinal))
        {
            var expectedLines = expected.Split('\n');
            var actualLines = actual.Split('\n');
            var max = Math.Max(expectedLines.Length, actualLines.Length);
            for (var i = 0; i < max; i++)
            {
                var expectedLine = i < expectedLines.Length ? expectedLines[i] : "<missing>";
                var actualLine = i < actualLines.Length ? actualLines[i] : "<missing>";
                if (!string.Equals(expectedLine, actualLine, StringComparison.Ordinal))
                {
                    Assert.Fail(
                        $"Public API differs from {BaselineFileName} at line {i + 1}.\n" +
                        $"Expected: {expectedLine}\nActual:   {actualLine}\n" +
                        $"Set {UpdateEnvironmentVariable}=1 to intentionally update the baseline.");
                }
            }
        }

        Assert.Equal(expected, actual);
    }

    private static string Normalize(string value)
    {
        return value.Replace("\r\n", "\n", StringComparison.Ordinal).TrimEnd('\n');
    }

    private static string GetBaselinePath([CallerFilePath] string sourceFile = "")
    {
        return Path.Combine(Path.GetDirectoryName(sourceFile)!, BaselineFileName);
    }

    private static string BuildSnapshot(IEnumerable<Assembly> moduleAssemblies)
    {
        var builder = new StringBuilder();
        // The compatibility facade keeps the Podargus.UI.WinForms identity; the public surface is aggregated from its modules.
        builder.AppendLine("assembly Podargus.UI.WinForms");

        var exportedTypes = moduleAssemblies
            .SelectMany(a => a.GetExportedTypes())
            .OrderBy(t => t.FullName, StringComparer.Ordinal)
            .ToList();
        Assert.Equal(exportedTypes.Count, exportedTypes.Select(t => t.FullName).Distinct(StringComparer.Ordinal).Count());

        foreach (var type in exportedTypes)
        {
            builder.AppendLine(FormatTypeHeader(type));
            foreach (var member in GetApiMembers(type))
            {
                builder.Append("  ").AppendLine(member);
            }
        }

        return builder.ToString();
    }

    private static string FormatTypeHeader(Type type)
    {
        var kind = type.IsEnum
            ? "enum"
            : type.IsInterface
                ? "interface"
                : type.IsValueType
                    ? "struct"
                    : typeof(Delegate).IsAssignableFrom(type)
                        ? "delegate"
                        : "class";

        var header = new StringBuilder();
        header.Append(kind).Append(' ').Append(FormatTypeName(type));
        if (type.BaseType != null && type.BaseType != typeof(object))
        {
            header.Append(" : ").Append(FormatTypeName(type.BaseType));
        }

        var interfaces = type.GetInterfaces()
            .Select(FormatTypeName)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();
        if (interfaces.Length > 0)
        {
            header.Append(interfaces.Length > 0 && header.ToString().Contains(" : ", StringComparison.Ordinal) ? ", " : " : ")
                .Append(string.Join(", ", interfaces));
        }

        return header.ToString();
    }

    private static IEnumerable<string> GetApiMembers(Type type)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
                                   BindingFlags.Instance | BindingFlags.Static |
                                   BindingFlags.DeclaredOnly;

        var members = new List<string>();

        if (type.IsEnum)
        {
            foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                         .Where(f => !f.IsSpecialName)
                         .OrderBy(f => f.GetRawConstantValue()))
            {
                members.Add($"value {field.Name} = {field.GetRawConstantValue()}");
            }

            return members;
        }

        foreach (var constructor in type.GetConstructors(flags)
                     .Where(c => IsApiAccessible(c))
                     .OrderBy(c => FormatParameters(c.GetParameters()), StringComparer.Ordinal))
        {
            members.Add($"ctor({FormatParameters(constructor.GetParameters())})");
        }

        foreach (var field in type.GetFields(flags)
                     .Where(f => !f.IsSpecialName && IsApiAccessible(f))
                     .OrderBy(f => f.Name, StringComparer.Ordinal))
        {
            var value = field.IsLiteral ? $" = {FormatValue(field.GetRawConstantValue())}" : string.Empty;
            members.Add($"field {Modifiers(field)}{FormatTypeName(field.FieldType)} {field.Name}{value}");
        }

        foreach (var property in type.GetProperties(flags)
                     .Where(p => IsApiAccessible(p) || IsApiAccessible(p.GetMethod) || IsApiAccessible(p.SetMethod))
                     .OrderBy(p => p.Name, StringComparer.Ordinal)
                     .ThenBy(p => p.GetIndexParameters().Length))
        {
            var getter = IsApiAccessible(property.GetMethod) ? "get; " : string.Empty;
            var setter = IsApiAccessible(property.SetMethod) ? "set; " : string.Empty;
            var index = property.GetIndexParameters();
            var indexSuffix = index.Length > 0 ? $"[{FormatParameters(index)}]" : string.Empty;
            var staticText = property.GetMethod?.IsStatic == true || property.SetMethod?.IsStatic == true ? "static " : string.Empty;
            members.Add($"property {staticText}{FormatTypeName(property.PropertyType)} {property.Name}{indexSuffix} {{ {getter}{setter}}}");
        }

        foreach (var eventInfo in type.GetEvents(flags)
                     .Where(e => IsApiAccessible(e.AddMethod) || IsApiAccessible(e.RemoveMethod))
                     .OrderBy(e => e.Name, StringComparer.Ordinal))
        {
            var staticText = eventInfo.AddMethod?.IsStatic == true ? "static " : string.Empty;
            members.Add($"event {staticText}{FormatTypeName(eventInfo.EventHandlerType!)} {eventInfo.Name}");
        }

        foreach (var method in type.GetMethods(flags)
                     .Where(m => !m.IsSpecialName && IsApiAccessible(m) && m.DeclaringType != typeof(object))
                     .OrderBy(m => m.Name, StringComparer.Ordinal)
                     .ThenBy(m => m.GetGenericArguments().Length)
                     .ThenBy(m => FormatParameters(m.GetParameters()), StringComparer.Ordinal))
        {
            var generic = method.IsGenericMethodDefinition
                ? $"<{string.Join(", ", method.GetGenericArguments().Select(a => a.Name))}>"
                : string.Empty;
            members.Add(
                $"method {Modifiers(method)}{FormatTypeName(method.ReturnType)} {method.Name}{generic}({FormatParameters(method.GetParameters())})");
        }

        members.Sort(StringComparer.Ordinal);
        return members;
    }

    private static bool IsApiAccessible(MethodBase? method)
    {
        return method != null && (method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly);
    }

    private static bool IsApiAccessible(FieldInfo field)
    {
        return field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly;
    }

    private static bool IsApiAccessible(PropertyInfo property)
    {
        var accessor = property.GetMethod ?? property.SetMethod;
        return IsApiAccessible(accessor);
    }

    private static string Modifiers(MethodBase method)
    {
        var builder = new StringBuilder();
        if (method.IsStatic) builder.Append("static ");
        if (method.IsAbstract) builder.Append("abstract ");
        else if (method.IsVirtual && !method.IsFinal) builder.Append("virtual ");
        return builder.ToString();
    }

    private static string Modifiers(FieldInfo field)
    {
        var builder = new StringBuilder();
        if (field.IsStatic) builder.Append("static ");
        if (field.IsInitOnly) builder.Append("readonly ");
        return builder.ToString();
    }

    private static string FormatParameters(ParameterInfo[] parameters)
    {
        return string.Join(", ", parameters.Select(parameter =>
        {
            var prefix = string.Empty;
            if (parameter.ParameterType.IsByRef)
            {
                prefix = parameter.IsOut ? "out " : parameter.IsIn ? "in " : "ref ";
            }
            else if (parameter.GetCustomAttribute<ParamArrayAttribute>() != null)
            {
                prefix = "params ";
            }

            var type = parameter.ParameterType.IsByRef
                ? parameter.ParameterType.GetElementType()!
                : parameter.ParameterType;
            var suffix = parameter.HasDefaultValue
                ? $" = {FormatValue(parameter.DefaultValue)}"
                : string.Empty;
            return $"{prefix}{FormatTypeName(type)} {parameter.Name}{suffix}";
        }));
    }

    private static string FormatValue(object? value)
    {
        return value switch
        {
            null => "null",
            string text => $"\"{text}\"",
            char character => $"'{character}'",
            bool boolean => boolean ? "true" : "false",
            float single => single.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + "f",
            double number => number.ToString("R", System.Globalization.CultureInfo.InvariantCulture),
            decimal decimalNumber => decimalNumber.ToString(System.Globalization.CultureInfo.InvariantCulture) + "m",
            _ => Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? "null"
        };
    }

    private static string FormatTypeName(Type type)
    {
        if (type.IsByRef)
        {
            return FormatTypeName(type.GetElementType()!) + "&";
        }

        if (type.IsArray)
        {
            return FormatTypeName(type.GetElementType()!) + "[" + new string(',', type.GetArrayRank() - 1) + "]";
        }

        if (type.IsGenericParameter)
        {
            return type.Name;
        }

        if (type.IsGenericType)
        {
            var definition = type.GetGenericTypeDefinition();
            var rawName = definition.FullName ?? definition.Name;
            var name = Regex.Replace(rawName, "`\\d+", string.Empty);
            var arguments = type.GetGenericArguments().Select(FormatTypeName);
            return $"{name}<{string.Join(", ", arguments)}>";
        }

        return type.FullName ?? type.Name;
    }
}
