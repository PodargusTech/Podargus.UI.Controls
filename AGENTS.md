# Podargus.UI.Controls — AGENTS.md

## Project Overview
- **Type**: WinForms UI component suite (NuGet package library)
- **Main product**: `Podargus.UI.WinForms` — single unified assembly with 10 controls
- **Frameworks**: Multi-targets `net472;net48;net6.0-windows;net8.0-windows`
- **Rendering**: Pure GDI+ (anti-aliased, hardware-accelerated), zero external dependencies
- **Package output**: Generated on build (`GeneratePackageOnBuild=true`)

## Repository Structure
```
src/
├── Podargus.UI.WinForms/       # Main flagship library (10 controls)
├── ModernButtons.WinForms/     # Individual control packages (legacy/optional)
├── ModernToggle.WinForms/
├── ModernTextBox.WinForms/
├── ModernDialogs.WinForms/
├── ModernProgressRing.WinFoms/
├── ModernDataGridView.WinForms/
├── ModernTabControl.WinForms/
├── ModernTrackBar.WinForms/
├── AdvancedImageViewer.WinForms/
├── ModernExpander.WinForms/
├── WinForm.Client8.0/          # Demo app referencing main library
├── WinForm.Client48/           # Demo app (.NET Framework 4.8)
└── WinForm.Client8.0.New/      # Newer demo app
```

## Key Build/Dev Commands
```bash
# Build all (Debug + Release)
dotnet build Podargus.UI.Controls.sln

# Build single project
dotnet build src/Podargus.UI.WinForms/Podargus.UI.WinForms.csproj -c Release

# Pack NuGet package (from main library)
dotnet pack src/Podargus.UI.WinForms/Podargus.UI.WinForms.csproj -c Release -o ./artifacts

# Run demo app
dotnet run --project src/WinForm.Client8.0/WinForm.Client8.0.csproj
```

## Critical Conventions
- **ImplicitUsings = disable**, **Nullable = disable** in all library projects (set in `Directory.Build.props`)
- **LangVersion = latest** (C# 12+ features allowed)
- **Root namespaces**: Controls use `Podargus.UI.WinForms.<ControlName>`; main library uses `Podargus.UI.WinForms`
- **Designer files**: Never hand-edit `*.Designer.cs` — they are generated
- **DebugType = none** for all configurations (symbols packed separately via `IncludeSymbols=true`)

## Package Versioning
- Version controlled in `Directory.Build.props`: `Version`, `AssemblyVersion`, `FileVersion`, `PackageVersion` (all 1.0.0)
- Individual control packages have their own versions (e.g., ModernButtons 1.1.0)
- Update all four version properties together for flagship releases

## Architecture Notes
- **Single assembly design**: All 10 controls compile into `Podargus.UI.WinForms.dll`
- **No project references** between control folders — they're organized by feature in one csproj
- **Dependencies**: Only `System.Windows.Forms` and `System.Design` (referenced explicitly)
- **Theme/Style system**: Global `ThemeMode` (Dark/Light) + `DesignStyle` (5 presets + Custom) enums per control

## Testing
- **No automated tests** in repository (no test projects, no CI)
- Verify changes manually via demo apps (`WinForm.Client8.0`, `WinForm.Client48`)

## Gotchas
| Issue | Detail |
|-------|--------|
| Nullable disabled | Library uses `disable` — don't add `?` annotations; demo apps use `enable` |
| No central package mgmt | No `Directory.Packages.props`; versions in each csproj / Directory.Build.props |
| No global.json | SDK version not pinned; uses machine default |
| Designer support | Controls have `[Designer]` attributes and `SubType=Component/UserControl/Form` in csproj |
| Multi-targeting quirks | `#if NET472_OR_GREATER` etc. used in code for framework-specific APIs |

## References
- `Directory.Build.props` — shared compiler/package settings
- `src/Podargus.UI.WinForms/README.md` — control catalog & usage examples
- Demo apps in `src/WinForm.Client*/` — integration verification