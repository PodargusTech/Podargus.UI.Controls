# Manual NuGet.org Publishing Guide (v2.0.0)

Step-by-step instructions for publishing the Podargus.UI 2.0.0 packages to
[NuGet.org](https://www.nuget.org) manually (no CI required). Written for
first-timers — follow the steps in order.

---

## 1. What you are publishing

Built with `dotnet pack Podargus.UI.Controls.sln -c Release -o artifacts`
(also produced automatically on every Release build):

| # | Package | File(s) | Push order |
|---|---------|---------|-----------|
| 1 | `Podargus.UI.WinForms.Core` | `.nupkg` + `.snupkg` | **first** |
| 2 | `Podargus.UI.WinForms.Controls` | `.nupkg` + `.snupkg` | second |
| 3 | `Podargus.UI.WinForms.Data` | `.nupkg` + `.snupkg` | second |
| 4 | `Podargus.UI.WinForms.Media` | `.nupkg` + `.snupkg` | second |
| 5 | `Podargus.UI.WinForms.Charts` | `.nupkg` + `.snupkg` | second |
| 6 | `Podargus.UI.WinForms` (facade/meta) | `.nupkg` + `.snupkg` | **last of the suite** |
| 7 | `Podargus.UI.Analyzers` | `.nupkg` (no symbols) | anytime |

- `.nupkg` = the package; `.snupkg` = its debug symbols (push to the **same**
  source right after the matching `.nupkg`).
- Order matters for a smooth consumer experience: dependents (facade) should be
  available no later than — ideally after — their dependencies.

## 2. Prerequisites

- [ ] **NuGet.org account** that is an **owner** of the `Podargus` organization
      (profile: https://www.nuget.org/profiles/Podargus). If the organization
      does not exist yet: nuget.org → sign in → avatar → **Organizations** →
      create `Podargus` (this reserves the org name for package IDs like
      `Podargus.UI.WinForms.*`).
- [ ] .NET SDK installed (`dotnet --version` ≥ 8).
- [ ] The 13 files in `artifacts\` (rebuild if missing):
      ```powershell
      dotnet pack Podargus.UI.Controls.sln -c Release -o artifacts
      ```
- [ ] **Pre-publish checklist** (see §6) — especially: branch merged to
      `master`, media placeholders replaced, versions confirmed `2.0.0`.

## 3. Option A — NuGet.org website (account, keys, management)

> **Heads-up:** nuget.org does **not** offer a browser file-upload for pushing
> package files — the website is used for account, organization, API-key, and
> package management. (The "Upload package" web tab you may have seen belongs to
> private-feed products like Azure DevOps Artifacts.) The actual file push is
> done in Option B (CLI) or Option C (REST API) — both take seconds.

What you do on the website, step by step:

1. Sign in at https://www.nuget.org.
2. **Create/verify the organization**: avatar → **Organizations** → ensure
   `Podargus` exists and your account is an owner.
3. **Create a scoped API key** (recommended over your account key):
   - Avatar → **API Keys** → **Add** (scope: *Specific package / organization*).
   - Name: `podargus-v2.0.0-push`.
   - Scopes: select the `Podargus` organization (covers all
     `Podargus.UI.*` IDs) — or add the seven package IDs individually.
   - Expiration: e.g. 1 day (rotate per release) — keys are shown **once**.
   - Permissions: **Push** only (unless you also need to unlist/manage — then
     add *Unlist or delete* too).
   - Click **Create**, copy the key immediately.
4. Package management lives under avatar → **Packages**: here you can view
   versions, unlist, or request deletion **after** publishing (§6 covers
   verification).

## 4. Option B — Push with the CLI (recommended)

Open PowerShell in the repository root:

```powershell
# 1. Keep the key out of command history:
$env:NUGET_API_KEY = '<paste-your-scoped-key>'

# 2. Push in dependency order (nupkg first, then its snupkg):
dotnet nuget push "artifacts\Podargus.UI.WinForms.Core.2.0.0.nupkg"     --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json
dotnet nuget push "artifacts\Podargus.UI.WinForms.Core.2.0.0.snupkg"    --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json

dotnet nuget push "artifacts\Podargus.UI.WinForms.Controls.2.0.0.nupkg" --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json
dotnet nuget push "artifacts\Podargus.UI.WinForms.Controls.2.0.0.snupkg" --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json

dotnet nuget push "artifacts\Podargus.UI.WinForms.Data.2.0.0.nupkg"     --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json
dotnet nuget push "artifacts\Podargus.UI.WinForms.Data.2.0.0.snupkg"    --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json

dotnet nuget push "artifacts\Podargus.UI.WinForms.Media.2.0.0.nupkg"    --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json
dotnet nuget push "artifacts\Podargus.UI.WinForms.Media.2.0.0.snupkg"   --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json

dotnet nuget push "artifacts\Podargus.UI.WinForms.Charts.2.0.0.nupkg"   --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json
dotnet nuget push "artifacts\Podargus.UI.WinForms.Charts.2.0.0.snupkg"  --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json

dotnet nuget push "artifacts\Podargus.UI.WinForms.2.0.0.nupkg"          --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json
dotnet nuget push "artifacts\Podargus.UI.WinForms.2.0.0.snupkg"         --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json

dotnet nuget push "artifacts\Podargus.UI.Analyzers.2.0.0.nupkg"         --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json

# 3. When done:
Remove-Item Env:NUGET_API_KEY
```

Shortcut (push everything at once — NuGet processes the folder; order is not
guaranteed, which is acceptable since all versions become available together):

```powershell
dotnet nuget push "artifacts\*" --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json --skip-duplicate
```

`--skip-duplicate` makes retries safe: files already published are skipped
instead of failing the whole run.

**Success looks like:** `Your package was pushed.` for every file.

## 5. Option C — Push with the REST API (no CLI)

PowerShell equivalent using the scoped key (same order as Option B):

```powershell
$key = '<paste-your-scoped-key>'
$source = 'https://api.nuget.org/v3/index.json'

# Resolve the package resource URL for the v3 index:
$index = Invoke-RestMethod -Uri $source
$pkgUrl = $index.resources | Where-Object { $_['@type'] -eq 'PackageBaseAddress/3.0.0' }['@id']

function Push-Package([string]$file) {
    $bytes = [System.IO.File]::ReadAllBytes((Resolve-Path $file))
    $id = [System.IO.Path]::GetFileNameWithoutExtension($file)
    Invoke-RestMethod -Method Put -Uri "$pkgUrl$id" `
        -Headers @{'X-NUGET-API-KEY' = $key} `
        -ContentType 'application/zip' -Body $bytes
    Write-Host "pushed $id"
}

Get-ChildItem artifacts\*.nupkg | ForEach-Object { Push-Package $_.FullName }
Get-ChildItem artifacts\*.snupkg | ForEach-Object { Push-Package $_.FullName }
```

> NuGet may require the package's full ID+version URL for nested pushes; if a
> PUT returns 404, push via the CLI (Option B) instead — it handles URL
> resolution automatically.

## 6. Pre-publish checklist (do this BEFORE pushing)

- [ ] `release/v2.0.0-publish-prep` (or its successor) is **merged into
      `master`** and pushed — every absolute README image/doc link points at
      `master` and 404s otherwise.
- [ ] `docs/media/` assets are the final rendered set (inventory:
      [media/README.md](media/README.md)); no `VIDEO_URL_HERE` blocks remain
      in any README.
- [ ] `dotnet build Podargus.UI.Controls.sln -c Release -warnaserror` → 0 warnings.
- [ ] `dotnet test tests\Podargus.UI.WinForms.Tests\... -c Release` → all green.
- [ ] Fresh `dotnet pack -c Release -o artifacts` produced all 13 files at
      version **2.0.0** (no stale 1.x files in `artifacts`).
- [ ] Spot-check one nuspec: `Podargus.UI.WinForms` repository URL is
      `https://github.com/PodargusTech/Podargus.UI.Controls`.

## 7. Post-upload verification

1. **Indexing**: a pushed package shows as *Committing* for a few minutes, then
   appears at `https://www.nuget.org/packages/<Id>/<Version>`. If it stays in
   error, the push response contains the reason (see §8).
2. **Package page checks** (do this for the facade first, then spot-check one
   module):
   - [ ] README renders: headings, tables, code blocks, **images load**
         (raw.githubusercontent URLs), badges OK.
   - [ ] Icon displays; title = "Podargus UI - The Complete Modern Windows
         Forms Component Suite"; description, tags, release notes present.
   - [ ] License shows **MIT**; copyright line present.
   - [ ] **Dependencies** tab: facade → 5 modules @ 2.0.0; modules → Core only;
         framework references (.NETFramework 4.7.2/4.8, net6.0-windows,
         net8.0-windows) listed.
   - [ ] Owner/organization shows `Podargus`.
3. **Fresh-install smoke test** (catches dependency/framework problems):

   ```powershell
   cd $env:TEMP; mkdir nuget-smoke; cd nuget-smoke
   dotnet new console -f net8.0
   dotnet add package Podargus.UI.WinForms --version 2.0.0 --source https://api.nuget.org/v3/index.json
   dotnet build
   ```

   Then confirm the package resolves and a token control compiles, e.g. add to
   `Program.cs`:

   ```csharp
   var picker = new Podargus.UI.WinForms.Calendar.ModernDatePicker();
   System.Console.WriteLine(picker.GetType().AssemblyQualifiedName);
   ```

4. **Download stats** appear on the package page within ~24 h.
5. **Version immutability**: a published version can never be overwritten.
   Mistakes are fixed by publishing the next version (2.0.1) and optionally
   **unlisting** the bad one (avatar → Packages → version → Unlist).

## 8. Troubleshooting

| Symptom | Cause | Fix |
|---------|-------|-----|
| `403 Forbidden` on push | Key expired, wrong scope, or not an org owner | Re-create the scoped key (§3.3); verify org ownership |
| `409 Conflict` | That exact version already exists | Versions are immutable — bump to 2.0.1 or unlist + wait (unlisted versions can't be re-pushed; use a new version) |
| `404 Not Found` on first push | Package ID prefix not owned by your org/account | IDs starting with `Podargus.` must be pushed by an account in the `Podargus` org (or the ID must be free); check nuget.org search for the ID first |
| Pushed but page 404s | Indexing delay / validation queue | Wait 5–30 min; check email for validation errors |
| `NU30005`/`NU5046` style pack warnings | Package rules (e.g., missing readme) | All v2.0.0 packages already pack README/icon/license — re-run `dotnet pack` and read warnings |
| Images broken on nuget.org | Raw URLs point at unmerged/unpushed `master` | Merge the release branch and push; URLs resolve automatically |

## 9. After the release

- Tag the release: `git tag v2.0.0 && git push origin v2.0.0` (the CHANGELOG
  compare links expect `v1.0.0`/`v2.0.0` tags).
- Update the README badges if desired (they read the latest version
  automatically).
- Announce: the org profile page (https://github.com/PodargusTech) and the
  NuGet profile (https://www.nuget.org/profiles/Podargus).
