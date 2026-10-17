using Podargus.UI.Controls.WinForms.ModernTrackBar.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForm.Client48
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Timer timer = new System.Windows.Forms.Timer();

            comboBox1.DataSource = Enum.GetValues(typeof(Themes));

            int value = 0;

            timer.Tick += (s, args) =>
            {
                value += 100;

                // Update the label with the current value of the slider
                modernTrackBar1.Value = value / timer.Interval; // Example: Update value based on timer interval


            };

            timer.Interval = 100; // Set the timer interval to 1 second
            timer.Start();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            modernTrackBar1.Theme = (Themes)comboBox1.SelectedItem;
        }

        private void modernToggle1_CheckedChanged(object sender, EventArgs e)
        {
            modernButton1.Enabled = modernToggle1.Checked;
        }
    }
}
