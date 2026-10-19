using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Podargus.UI.WinForms.TrackBar.Enums
{
    //public enum ThemeMode
    //{
    //    Custom,
    //    PodargusSpecial,
    //    DarkMode,
    //    LightMode,
    //    NeonBlue,
    //    EmeraldGreen
    //}


    // Your exact legacy theme enum!
    public enum ThemeMode
    {
        Custom,
        PodargusSpecial,
        DarkMode,
        LightMode,
        NeonBlue,
        EmeraldGreen
    }

    // The 10 New Physical Thumb Shapes
    public enum TrackBarAppearanceStyle
    {
        Standard,
        Pill,
        Leaf,
        CutCorners,
        Hexagon,
        TearDrop,
        Trapezoid,
        Underline,
        Ghost,
        Elevated3D
    }
    // BRAND NEW: Layout Mode for Compact / Expanded views
    public enum TrackBarLayoutMode { Expanded, Compact }
}
