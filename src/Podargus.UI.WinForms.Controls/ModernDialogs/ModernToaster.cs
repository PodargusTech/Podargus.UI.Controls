using Podargus.UI.WinForms.ModernDialogs.Enums;
using Podargus.UI.WinForms.ModernDialogs.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Podargus.UI.WinForms.ModernDialogs
{
    /// <summary>
    /// Public static API for displaying non-blocking toast notifications.
    /// </summary>
    [DebuggerStepThrough]
    public static class ModernToast
    {
        private static readonly List<ToasterForm> _activeToasters = new List<ToasterForm>();

        public static void Show(string title, string message, ToasterType type = ToasterType.Info, int duration = 3000)
        {
            Show(title, message, type, duration, null);
        }

        public static void Show(string title, string message, ToasterType type, int duration, ModernToastOptions? options)
        {
            if (Application.OpenForms.Count == 0) return;

            Form? mainForm = null;
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                var candidate = Application.OpenForms[i];
                if (candidate is ToasterForm) continue;
                if (candidate != null && candidate.IsHandleCreated && !candidate.IsDisposed && candidate.Visible)
                {
                    mainForm = candidate;
                    break;
                }
            }
            if (mainForm == null) return;
            if (mainForm.IsDisposed || !mainForm.IsHandleCreated) return;
            if (mainForm.InvokeRequired)
            {
                try
                {
                    mainForm.BeginInvoke((MethodInvoker)delegate { Show(title, message, type, duration, options); });
                }
                catch (InvalidOperationException ex) { Debug.WriteLine(ex); }
                return;
            }

            var toaster = new ToasterForm(title ?? string.Empty, message ?? string.Empty, type, duration, options);
            var screenTarget = Screen.FromControl(mainForm);
            toaster.ScreenTarget = screenTarget;
            _activeToasters.Add(toaster);
            toaster.FormClosed += (s, e) =>
            {
                _activeToasters.Remove(toaster);
                RepositionToasts(screenTarget);
                toaster.Dispose();
            };

            toaster.Show(mainForm);
            RepositionToasts(screenTarget);
        }

        private static void RepositionToasts(Screen screenTarget)
        {
            Rectangle area = screenTarget.WorkingArea;
            var groups = new Dictionary<ModernToastPlacement, List<ToasterForm>>();

            foreach (var toast in _activeToasters)
            {
                if (toast.IsDisposed || toast.ScreenTarget == null ||
                    !string.Equals(toast.ScreenTarget.DeviceName, screenTarget.DeviceName, StringComparison.OrdinalIgnoreCase)) continue;
                if (toast.Placement == ModernToastPlacement.Manual)
                {
                    if (toast.ManualLocation.HasValue) toast.Location = toast.ManualLocation.Value;
                    continue;
                }
                if (!groups.TryGetValue(toast.Placement, out var list))
                {
                    list = new List<ToasterForm>();
                    groups.Add(toast.Placement, list);
                }
                list.Add(toast);
            }

            const int margin = 20;
            const int spacing = 10;
            foreach (var pair in groups)
            {
                var list = pair.Value;
                if (pair.Key == ModernToastPlacement.Center)
                {
                    int totalHeight = 0;
                    foreach (var toast in list) totalHeight += toast.Height;
                    totalHeight += Math.Max(0, list.Count - 1) * spacing;
                    int y = area.Top + (area.Height - totalHeight) / 2;
                    foreach (var toast in list)
                    {
                        int x = area.Left + (area.Width - toast.Width) / 2;
                        toast.Location = new Point(
                            Math.Max(area.Left, Math.Min(area.Right - toast.Width, x)),
                            Math.Max(area.Top, Math.Min(area.Bottom - toast.Height, y)));
                        y += toast.Height + spacing;
                    }
                    continue;
                }

                int yOffset = margin;
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    var toast = list[i];
                    bool rightSide = pair.Key == ModernToastPlacement.BottomRight || pair.Key == ModernToastPlacement.TopRight;
                    bool bottomSide = pair.Key == ModernToastPlacement.BottomRight || pair.Key == ModernToastPlacement.BottomLeft;
                    int x = rightSide ? area.Right - toast.Width - margin : area.Left + margin;
                    int y = bottomSide ? area.Bottom - toast.Height - yOffset : area.Top + yOffset;
                    x = Math.Max(area.Left, Math.Min(area.Right - toast.Width, x));
                    y = Math.Max(area.Top, Math.Min(area.Bottom - toast.Height, y));
                    toast.Location = new Point(x, y);
                    yOffset += toast.Height + spacing;
                }
            }
        }
    }

}
