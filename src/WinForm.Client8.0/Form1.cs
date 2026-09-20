using Podargus.UI.Controls.WinForms.ModernDialogs;
using Podargus.UI.Controls.WinForms.ModernDialogs.Helpers;
using Podargus.UI.Controls.WinForms.ModernTrackBar.Enums;
using System.Drawing.Drawing2D;
using Timer = System.Windows.Forms.Timer;

namespace WinForm.Client8._0
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ////comboBox1.DataSource = Enum.GetValues(typeof(Themes));
            //ModernNotificationConfig.Theme = Podargus.UI.Controls.WinForms.ModernDialogs.Enums.NotificationThemeMode.Light;
            //ModernMessageBox.Show("This is a modern message box.", "Modern Message Box",MessageBoxButtons.YesNoCancel,Podargus.UI.Controls.WinForms.ModernDialogs.Enums.ModernMessageIcon.Error);
            //ModernToast.Show("This is a modern toaster notification.", "Modern Toaster",Podargus.UI.Controls.WinForms.ModernDialogs.Enums.ToasterType.Info,3000);

           

            Timer timer = new System.Windows.Forms.Timer();

            int value = 0;

            timer.Tick += (s, args) =>
            {
                value += 1000;

                // Update the label with the current value of the slider
                modernTrackBar1.Value = value / timer.Interval; // Example: Update value based on timer interval
                modernTrackBar2.Value = value / timer.Interval; // Example: Update value based on timer interval
                modernTrackBar3.Value = value / timer.Interval; // Example: Update value based on timer interval
                modernTrackBar4.Value = value / timer.Interval; // Example: Update value based on timer interval
                modernTrackBar5.Value = value / timer.Interval; // Example: Update value based on timer interval
                modernTrackBar6.Value = value / timer.Interval; // Example: Update value based on timer interval
            };

            timer.Interval = 1000; // Set the timer interval to 1 second
            timer.Start();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //modernTrackBar1.Theme = (Themes)comboBox1.SelectedItem;
        }
    }
}
