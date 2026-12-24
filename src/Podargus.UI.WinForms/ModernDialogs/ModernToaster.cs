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
            if (Application.OpenForms.Count == 0) return;

            Form? mainForm = null;
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                var candidate = Application.OpenForms[i];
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
                    mainForm.BeginInvoke((MethodInvoker)delegate { Show(title, message, type, duration); });
                }
                catch (InvalidOperationException ex) { Debug.WriteLine(ex); }
                return;
            }

            var toaster = new ToasterForm(title ?? string.Empty, message ?? string.Empty, type, duration);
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
            var area = screenTarget.WorkingArea;
            int yOffset = 20;
            for (int i = _activeToasters.Count - 1; i >= 0; i--)
            {
                var toast = _activeToasters[i];
                if (toast.IsDisposed || toast.ScreenTarget != screenTarget) continue;
                toast.Location = new Point(area.Right - toast.Width - 20, area.Bottom - toast.Height - yOffset);
                yOffset += toast.Height + 10;
            }
        }
    }

}