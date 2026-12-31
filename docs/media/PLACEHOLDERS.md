# docs/media — Visual Asset Checklist

Every image referenced by the READMEs lives in this folder and is linked with
**absolute** `raw.githubusercontent.com` URLs (required by NuGet.org, which does
not render relative paths):

```
https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/<file>
```

> **Important:** these URLs only resolve once this branch is merged into the
> repository's default branch (`master`) and pushed. Until then the README
> images will 404.

## Current status

| File | Status | What it should show |
|------|--------|---------------------|
| `inputs.png` | ⚠️ PLACEHOLDER | Actions & inputs: buttons, toggles, text boxes, combo box, check/radio, numeric box |
| `sliders-pickers.png` | ⚠️ PLACEHOLDER | Track bar, range slider, color picker, time picker, calendar |
| `lists-navigation.png` | ⚠️ PLACEHOLDER | List box, list view, tree view, pagination, sidebar, menu, breadcrumb |
| `surfaces-feedback.png` | ⚠️ PLACEHOLDER | Cards, surfaces, badges, banner, skeleton, busy overlay, progress ring |
| `dialogs-overlays.png` | ⚠️ PLACEHOLDER | Message box, toasts, tooltip, popover, context menu |
| `image-carousel.png` | ⚠️ PLACEHOLDER | Image carousel with prev/next buttons and dot indicators |
| `charts.png` | ⚠️ PLACEHOLDER | Gauge, speedometer, sparkline, chart |
| `theming-styles.png` | ⚠️ PLACEHOLDER | Dark/Light switch + the 5 design styles side by side |
| `keyboard-accessibility.png` | ⚠️ PLACEHOLDER | Keyboard navigation with visible focus rings |
| `video-walkthrough-thumb.png` | ⚠️ PLACEHOLDER | Video thumbnail — also set the real video URL (see "Videos" below) |

### Already-live visuals (no action required, optional re-record)

These are hosted in the (legacy) `COxRIPMIZO/GRIT.UI.Controls.Assets` repository
and currently resolve:

| Visual | URL |
|--------|-----|
| Suite showcase GIF (README hero) | `.../GRIT.UI.Controls.Assets/main/WinForms/Podargus.UI.WinForms/SuiteShowcase.gif` |
| ModernDataGridView demo GIF | `.../GRIT.UI.Controls.Assets/main/WinForms/ModernDataGridView.WinForms/ThemeAndStyle.gif` |
| AdvancedImageViewer demo GIF | `.../GRIT.UI.Controls.Assets/main/WinForms/AdvancedImageViewer.WinForm/Theme%26Style.gif` |

Optional: re-record these against the v2 demo app and move them into
`docs/media/` (e.g. `suite-showcase.gif`, `datagrid.gif`, `image-viewer.gif`),
then update the README links. The v1 recordings show the same control families.

## How to record the replacements

1. Run the demo app:
   ```powershell
   dotnet run --project src/WinForm.Client8.0/WinForm.Client8.0.csproj
   ```
2. Use the demo tab named in the table above (the "How to record" hint is baked
   into each placeholder image itself).
3. Capture with **ScreenToGif** (recommended for GIFs) or **OBS Studio**
   (screen region → MP4, then convert). For static screenshots, any snipping
   tool works.
4. Guidelines:
   - Width **800–1000 px** (NuGet README column renders best ≤ 900 px).
   - GIFs ≤ **5 MB** (larger files slow the nuget.org page); PNGs ≤ **1 MB**.
   - Dark theme looks best on nuget.org's light README background — add a 1 px
     border or export on a neutral background if needed.
5. Drop the new file into `docs/media/` **using the exact same file name**
   (overwrite the placeholder). If you record a GIF instead of a PNG, also
   update the README links (`inputs.png` → `inputs.gif`, etc.).
6. Commit and push to `master` — the absolute README URLs pick the new files up
   automatically (no link changes needed for same-name replacements).

## Videos

NuGet.org does not render embedded `<video>` tags. The READMEs therefore link a
clickable thumbnail to the video:

```markdown
[![Podargus UI walkthrough](https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/video-walkthrough-thumb.png)](https://www.youtube.com/watch?v=VIDEO_ID)
```

**TODO before publishing:**
1. Replace `video-walkthrough-thumb.png` with a real frame from the walkthrough.
2. Set the real video URL in:
   - `src/Podargus.UI.WinForms/README.md` ("See it in action" → Videos)
   - `README.md` (repo root, "Preview" → Videos)
   Both currently contain a clearly marked `VIDEO_URL_HERE` placeholder.
   If no video exists yet, delete the video block from both READMEs before
   publishing (a broken thumbnail link looks worse than no video).

## Verification after replacing

```powershell
# From a browser or PowerShell, confirm each URL returns 200 after pushing:
Invoke-WebRequest -Method Head "https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/inputs.png"
```

Then check the nuget.org package page renders the images after the next publish
(indexing takes a few minutes).
