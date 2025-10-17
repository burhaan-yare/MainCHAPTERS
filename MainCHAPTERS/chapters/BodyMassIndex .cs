using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainCHAPTERS
{
    public partial class BodyMassIndex : Form
    {
        public BodyMassIndex()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double weight, height;

            // Validate input
            if (!double.TryParse(txtWeight.Text, out weight) || weight <= 0)
            {
                MessageBox.Show("Please enter a valid weight.");
                return;
            }

            if (!double.TryParse(txtHeight.Text, out height) || height <= 0)
            {
                MessageBox.Show("Please enter a valid height.");
                return;
            }

            // Calculate BMI
            double bmi = (weight * 703) / (height * height);

            // Display result
            lblResult.Text = $"Your BMI is: {bmi:F2}\n";

            // Optional classification
            if (bmi < 18.5)
                lblResult.Text += "You are underweight.";
            else if (bmi < 25)
                lblResult.Text += "You have a normal weight.";
            else if (bmi < 30)
                lblResult.Text += "You are overweight.";
            else
                lblResult.Text += "You are obese.";
        }
    }
}
