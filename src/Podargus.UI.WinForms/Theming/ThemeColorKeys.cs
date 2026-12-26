using System.Collections.Generic;

namespace Podargus.UI.WinForms.Theming;

/// <summary>
/// Standardized color keys for the CSS-variable-like theme system.
/// Each key maps to a semantic color role that controls can consume.
/// </summary>
public static class ThemeColorKeys
{
    // Surface colors
    public const string Surface = "surface";
    public const string SurfaceHover = "surface.hover";
    public const string SurfacePressed = "surface.pressed";
    public const string SurfaceDisabled = "surface.disabled";
    public const string SurfaceElevated = "surface.elevated";

    // Background colors
    public const string Background = "background";
    public const string BackgroundSecondary = "background.secondary";
    public const string BackgroundTertiary = "background.tertiary";

    // Border colors
    public const string Border = "border";
    public const string BorderHover = "border.hover";
    public const string BorderFocus = "border.focus";
    public const string BorderDisabled = "border.disabled";

    // Text colors
    public const string TextPrimary = "text.primary";
    public const string TextSecondary = "text.secondary";
    public const string TextDisabled = "text.disabled";
    public const string TextOnPrimary = "text.on-primary";
    public const string TextOnSurface = "text.on-surface";

    // Accent/Brand colors
    public const string Primary = "primary";
    public const string PrimaryHover = "primary.hover";
    public const string PrimaryPressed = "primary.pressed";
    public const string PrimaryDisabled = "primary.disabled";
    public const string OnPrimary = "on-primary";

    public const string Secondary = "secondary";
    public const string SecondaryHover = "secondary.hover";

    // State colors
    public const string Success = "success";
    public const string Warning = "warning";
    public const string Error = "error";
    public const string Info = "info";

    // Shadow/Elevation
    public const string Shadow = "shadow";
    public const string ShadowHover = "shadow.hover";
    public const string ShadowPressed = "shadow.pressed";

    // Focus ring
    public const string FocusRing = "focus-ring";
    public const string FocusRingOffset = "focus-ring.offset";

    // Scrollbar
    public const string ScrollbarTrack = "scrollbar.track";
    public const string ScrollbarThumb = "scrollbar.thumb";
    public const string ScrollbarThumbHover = "scrollbar.thumb.hover";

    // Selection
    public const string Selection = "selection";
    public const string SelectionText = "selection.text";

    // Divider/Separator
    public const string Divider = "divider";

    // Tooltip
    public const string TooltipBg = "tooltip.bg";
    public const string TooltipText = "tooltip.text";

    // Overlay/Modal
    public const string Overlay = "overlay";
    public const string ModalBg = "modal.bg";

    // Skeleton/Placeholder
    public const string Skeleton = "skeleton";
    public const string SkeletonHighlight = "skeleton.highlight";

    /// <summary>
    /// All defined color keys for validation/iteration.
    /// </summary>
    public static readonly IReadOnlyList<string> AllKeys = new[]
    {
        Surface, SurfaceHover, SurfacePressed, SurfaceDisabled, SurfaceElevated,
        Background, BackgroundSecondary, BackgroundTertiary,
        Border, BorderHover, BorderFocus, BorderDisabled,
        TextPrimary, TextSecondary, TextDisabled, TextOnPrimary, TextOnSurface,
        Primary, PrimaryHover, PrimaryPressed, PrimaryDisabled, OnPrimary,
        Secondary, SecondaryHover,
        Success, Warning, Error, Info,
        Shadow, ShadowHover, ShadowPressed,
        FocusRing, FocusRingOffset,
        ScrollbarTrack, ScrollbarThumb, ScrollbarThumbHover,
        Selection, SelectionText,
        Divider,
        TooltipBg, TooltipText,
        Overlay, ModalBg,
        Skeleton, SkeletonHighlight
    };
}
