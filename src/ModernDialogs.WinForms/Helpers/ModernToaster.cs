using GRIT.UI.Controls.WinForms.ModernDialogs.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GRIT.UI.Controls.WinForms.ModernDialogs.Helpers
{
    public static class ModernToaster
    {
        private static List<ToasterForm> _activeToasters = new List<ToasterForm>();

        public static void Show(string title, string message, ToasterType type = ToasterType.Info, int duration = 3000)
        {
            if (Application.OpenForms.Count == 0) return;

            var mainForm = Application.OpenForms[0];
            if (mainForm.InvokeRequired)
            {
                mainForm.BeginInvoke((MethodInvoker)delegate { Show(title, message, type, duration); });
                return;
            }

            var toaster = new ToasterForm(title, message, type, duration);

            int yOffset = 20;
            foreach (var t in _activeToasters)
            {
                if (t.Screen == Screen.FromControl(mainForm))
                    yOffset += t.Height + 10;
            }

            var screen = Screen.FromControl(mainForm).WorkingArea;
            toaster.Location = new Point(screen.Right - toaster.Width - 20, screen.Bottom - toaster.Height - yOffset);

            _activeToasters.Add(toaster);
            toaster.FormClosed += (s, e) => { _activeToasters.Remove(toaster); };

            toaster.Show(mainForm);
        }
    }
}
