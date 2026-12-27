using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Podargus.UI.WinForms.Charts;
using Podargus.UI.WinForms.Core.Theming;
using Podargus.UI.WinForms.DataGridView;
using Podargus.UI.WinForms.ImageViewer;
using Podargus.UI.WinForms.Toggle;
using Xunit;

namespace Podargus.UI.WinForms.Tests;

public class AssemblySplitCompatibilityTests
{
    private const string FacadeAssemblyName = "Podargus.UI.WinForms";
    private const string CoreAssemblyName = "Podargus.UI.WinForms.Core";
    private const string ControlsAssemblyName = "Podargus.UI.WinForms.Controls";
    private const string DataAssemblyName = "Podargus.UI.WinForms.Data";
    private const string MediaAssemblyName = "Podargus.UI.WinForms.Media";
    private const string ChartsAssemblyName = "Podargus.UI.WinForms.Charts";

    private static Assembly CoreAssembly => typeof(ThemeTokenResolver).Assembly;

    private static Assembly ControlsAssembly => typeof(ModernToggle).Assembly;

    private static Assembly DataAssembly => typeof(ModernDataGridView).Assembly;

    private static Assembly MediaAssembly => typeof(AdvancedImageViewer).Assembly;

    private static Assembly ChartsAssembly => typeof(ModernChart).Assembly;

    private static Assembly FacadeAssembly => Assembly.Load(FacadeAssemblyName);

    private static Assembly[] ModuleAssemblies => new[] { CoreAssembly, ControlsAssembly, DataAssembly, MediaAssembly, ChartsAssembly };

    [Fact]
    public void Modules_HaveExpectedAssemblyNamesAndSplitPublicTypes()
    {
        Assert.Equal(CoreAssemblyName, CoreAssembly.GetName().Name);
        Assert.Equal(ControlsAssemblyName, ControlsAssembly.GetName().Name);
        Assert.Equal(DataAssemblyName, DataAssembly.GetName().Name);
        Assert.Equal(MediaAssemblyName, MediaAssembly.GetName().Name);
        Assert.Equal(ChartsAssemblyName, ChartsAssembly.GetName().Name);
        Assert.Equal(FacadeAssemblyName, FacadeAssembly.GetName().Name);

        Assert.Contains(CoreAssembly.GetExportedTypes(), t => t.FullName == typeof(ThemeTokenResolver).FullName);
        Assert.Contains(ControlsAssembly.GetExportedTypes(), t => t.FullName == typeof(ModernToggle).FullName);
        Assert.Contains(DataAssembly.GetExportedTypes(), t => t.FullName == typeof(ModernDataGridView).FullName);
        Assert.Contains(MediaAssembly.GetExportedTypes(), t => t.FullName == typeof(AdvancedImageViewer).FullName);
        Assert.Contains(ChartsAssembly.GetExportedTypes(), t => t.FullName == typeof(ModernChart).FullName);

        Assert.DoesNotContain(ControlsAssembly.GetExportedTypes(), t => t.Namespace?.StartsWith("Podargus.UI.WinForms.Core", StringComparison.Ordinal) == true);
        Assert.DoesNotContain(DataAssembly.GetExportedTypes(), t => t.Namespace?.StartsWith("Podargus.UI.WinForms.Core", StringComparison.Ordinal) == true);
        Assert.DoesNotContain(MediaAssembly.GetExportedTypes(), t => t.Namespace?.StartsWith("Podargus.UI.WinForms.Core", StringComparison.Ordinal) == true);
    }

    [Fact]
    public void Facade_ForwardsEveryPublicModuleType()
    {
        var facade = FacadeAssembly;
        var forwarded = facade.GetForwardedTypes()
            .ToDictionary(t => t.FullName ?? t.Name, StringComparer.Ordinal);

        var moduleTypes = ModuleAssemblies
            .SelectMany(a => a.GetExportedTypes())
            .ToList();

        Assert.NotEmpty(moduleTypes);
        foreach (var type in moduleTypes)
        {
            var fullName = type.FullName;
            Assert.NotNull(fullName);
            Assert.True(forwarded.TryGetValue(fullName!, out var forwardedType),
                $"Facade does not forward {fullName}.");
            Assert.Equal(type.Assembly.GetName().Name, forwardedType!.Assembly.GetName().Name);
        }

        Assert.Equal(forwarded.Count, moduleTypes.Count);
    }

    [Fact]
    public void Facade_ResolvesLegacyAssemblyQualifiedNames()
    {
        _ = FacadeAssembly;

        var sampleTypes = new[]
        {
            typeof(ThemeTokenResolver),
            typeof(ModernToggle),
            typeof(ModernDataGridView),
            typeof(AdvancedImageViewer)
        };

        foreach (var type in sampleTypes)
        {
            var resolved = Type.GetType($"{type.FullName}, {FacadeAssemblyName}", throwOnError: true);
            Assert.NotNull(resolved);
            Assert.Equal(type.FullName, resolved!.FullName);
            Assert.Equal(type.Assembly.GetName().Name, resolved.Assembly.GetName().Name);
        }
    }

    [Fact]
    public void ModuleAssemblies_DependOnlyOnCore()
    {
        Assert.Empty(GetPodargusAssemblyReferences(CoreAssembly));

        Assert.Equal(new[] { CoreAssemblyName }, GetPodargusAssemblyReferences(ControlsAssembly));
        Assert.Equal(new[] { CoreAssemblyName }, GetPodargusAssemblyReferences(DataAssembly));
        Assert.Equal(new[] { CoreAssemblyName }, GetPodargusAssemblyReferences(MediaAssembly));
        Assert.Equal(new[] { CoreAssemblyName }, GetPodargusAssemblyReferences(ChartsAssembly));

        Assert.Equal(
            new[] { ChartsAssemblyName, ControlsAssemblyName, CoreAssemblyName, DataAssemblyName, MediaAssemblyName },
            GetPodargusAssemblyReferences(FacadeAssembly));
    }

    [Fact]
    public void ModuleAssemblies_ExposeInternalsToTests()
    {
        foreach (var assembly in ModuleAssemblies)
        {
            var internalsVisibleTo = assembly.GetCustomAttributes<InternalsVisibleToAttribute>()
                .Select(attribute => attribute.AssemblyName)
                .ToList();
            Assert.Contains("Podargus.UI.WinForms.Tests", internalsVisibleTo);
        }
    }

    [Fact]
    public void FacadeProject_ReferencesEveryModuleAndKeepsMetaPackageIdentity()
    {
        var repoRoot = GetRepositoryRoot();
        var facadeProjectPath = Path.Combine(repoRoot, "src", FacadeAssemblyName, $"{FacadeAssemblyName}.csproj");
        Assert.True(File.Exists(facadeProjectPath));

        var projectText = File.ReadAllText(facadeProjectPath);
        Assert.Contains($"<PackageId>{FacadeAssemblyName}</PackageId>", projectText, StringComparison.Ordinal);
        foreach (var module in new[] { CoreAssemblyName, ControlsAssemblyName, DataAssemblyName, MediaAssemblyName })
        {
            Assert.Contains($"..\\{module}\\{module}.csproj", projectText, StringComparison.Ordinal);
        }
    }

    private static string[] GetPodargusAssemblyReferences(Assembly assembly)
    {
        return assembly.GetReferencedAssemblies()
            .Select(reference => reference.Name ?? string.Empty)
            .Where(name => name.StartsWith("Podargus.UI.WinForms", StringComparison.Ordinal))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();
    }

    private static string GetRepositoryRoot([CallerFilePath] string sourceFile = "")
    {
        return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(sourceFile)!, "..", ".."));
    }
}
