# docs/media — Visual Asset Inventory

Final rendered assets for the Podargus UI READMEs (NuGet.org + GitHub). Every
image here is referenced with **absolute** `raw.githubusercontent.com` URLs
(required by NuGet.org, which does not render relative paths):

```
https://raw.githubusercontent.com/PodargusTech/Podargus.UI.Controls/master/docs/media/<file>
```

> **Important:** these URLs only resolve once the release branch is merged into
> the repository's default branch (`master`) and pushed.

All assets below were **programmatically rendered from the real shipped
controls** (`DrawToBitmap` on the v2.0.0 facade, dark demo aesthetic, 800×450) —
not screen recordings. Animated GIFs were encoded frame-by-frame with property
drives per frame (gauge sweeps, selection walking, style cycling, carousel
transitions), 100–450 ms/frame, infinite loop.

## Inventory

| File | Kind | Shows |
|------|------|-------|
| `inputs.png` | PNG | Actions & inputs: buttons (primary/standard/pill/disabled), toggles, check/radio, search & password boxes, combos, drop-down button, numeric boxes |
| `sliders-pickers.png` | PNG | ModernCalendar, ModernTrackBar, ModernRangeSlider, ModernColorPicker, ModernTimePicker, ModernDatePicker |
| `lists-navigation.png` | PNG | ModernSidebar, ModernListBox, ModernTreeView, ModernPagination, ModernMenu, ModernBreadcrumb, ModernListView |
| `lists-navigation.gif` | GIF (10f) | Tree expand/collapse + selection walking, sidebar selection, pagination paging |
| `surfaces-feedback.png` | PNG | ModernCard, ModernSurfacePanel, ModernProgressRing, ModernBadge variants, ModernBanner, ModernBusyOverlay, ModernSkeleton |
| `dialogs-overlays.png` | PNG | ModernPopover, ModernContextMenu, and a live-captured ModernToolTip popup (message boxes & toasts are layered windows — covered by in-image captions) |
| `image-carousel.png` | PNG | ModernImageCarousel with prev/next buttons and dot indicators |
| `carousel.gif` | GIF (9f) | Carousel slide transitions across 3 loops |
| `charts.png` | PNG | ModernGauge, ModernSpeedometer, ModernSparkline (line + bar), ModernChart (2-series line) |
| `charts.gif` | GIF (10f) | Gauge/speedometer value sweeps, sliding sparkline window, growing chart series |
| `theming-styles.png` | PNG | The 5 design styles side by side (Dark) |
| `theming-styles.gif` | GIF (10f) | Design-style cycling (DashboardPremium → Cyberpunk, 2 loops) |
| `keyboard-accessibility.png` | PNG | Focused ModernListBox (real focus ring), tree, pagination, range slider + key map |
| `keyboard-accessibility.gif` | GIF (10f) | Selection walking with range thumbs and pagination following |

### External (legacy) demo recordings — still live, optional to replace

Hosted in `COxRIPMIZO/GRIT.UI.Controls.Assets` (v1-era recordings of the same
control families; referenced by the flagship README):

- `WinForms/Podargus.UI.WinForms/SuiteShowcase.gif` (README hero)
- `WinForms/ModernDataGridView.WinForms/ThemeAndStyle.gif`
- `WinForms/AdvancedImageViewer.WinForm/Theme%26Style.gif`

Optional future work: re-record these against the v2 demo app and move them
into this folder, then update the flagship README links.

## Regenerating

Assets are produced by a scratch render harness (kept outside the repository to
avoid solution/packaging surface; it references the flagship project and the
WPF `GifBitmapEncoder` for animated GIFs, with a byte-level patcher for frame
delays and the NETSCAPE2.0 loop extension). Ask the agent to "regenerate the
docs/media assets" and it will rebuild the harness, re-render everything, and
run the same sanity checks (dimensions, color variance, GIF frame/loop/delay
verification).

## Size guidelines (for any future manual additions)

- Width 800–1000 px; PNG ≤ 1 MB; GIF ≤ ~2 MB (current GIFs: 0.74–1.1 MB).
- Keep the dark `#18181E` background for consistency with the suite aesthetic.
