using GRIT.UI.Controls.WinForms.ModernTrackBar.Enums;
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
            //comboBox1.DataSource = Enum.GetValues(typeof(Themes));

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
