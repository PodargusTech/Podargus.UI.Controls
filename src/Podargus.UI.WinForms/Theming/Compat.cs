using System;
using System.Runtime.CompilerServices;

namespace Podargus.UI.WinForms.Theming
{
    /// <summary>
    /// Compatibility shims for .NET Framework 4.7.2/4.8
    /// </summary>
    internal static class Compat
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
