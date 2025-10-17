using System;
using System.Windows.Forms;

namespace MainCHAPTERS
{
    public partial class DistanceTraveled : Form
    {
        public DistanceTraveled()
        {
            InitializeComponent();
        }

        // ✅ This method calculates and shows distance
        private void ShowDistance(int hours)
        {
            if (double.TryParse(txtSpeed.Text, out double speed) && speed > 0)
            {
                double distance = speed * hours;
                lblResult.Text = $"In {hours} hours, the car will travel {distance} miles.";
            }
            else
            {
                MessageBox.Show("Please enter a valid positive number for speed.", "Input Error");
            }
        }

        // ✅ Button: 5 Hours
        private void btn5Hours_Click(object sender, EventArgs e)
        {
            ShowDistance(5);
        }

        // ✅ Button: 8 Hours
        private void btn8Hours_Click(object sender, EventArgs e)
        {
            ShowDistance(8);
        }

        // ✅ Button: 12 Hours
        private void btn12Hours_Click(object sender, EventArgs e)
        {
            ShowDistance(12);
        }

        // Optional: Label click event (can be empty or removed)
        private void lblResult_Click(object sender, EventArgs e)
        {
            // You don't need to do anything here
        }
    }
}
