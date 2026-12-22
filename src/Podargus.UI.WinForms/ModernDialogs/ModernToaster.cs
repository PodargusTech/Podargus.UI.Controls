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

            var mainForm = Application.OpenForms[0];
            if (mainForm == null) return;
            if (mainForm.InvokeRequired)
            {
                mainForm.BeginInvoke((MethodInvoker)delegate { Show(title, message, type, duration); });
                return;
            }

            var toaster = new ToasterForm(title, message, type, duration);

            int yOffset = 20;
            foreach (var t in _activeToasters)
            {
                if (t.ScreenTarget != null && t.ScreenTarget == Screen.FromControl(mainForm))
                    yOffset += t.Height + 10;
            }

            var screen = Screen.FromControl(mainForm).WorkingArea;
            toaster.Location = new Point(screen.Right - toaster.Width - 20, screen.Bottom - toaster.Height - yOffset);
            toaster.ScreenTarget = Screen.FromControl(mainForm);

            _activeToasters.Add(toaster);
            toaster.FormClosed += (s, e) => { _activeToasters.Remove(toaster); };

            toaster.Show(mainForm);
        }
    }

}