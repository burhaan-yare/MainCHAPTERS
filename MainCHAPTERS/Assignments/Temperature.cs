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
    public partial class Temperature : Form
    {
        public Temperature()
        {
            InitializeComponent();
        }

        private void btnToFahrenheit_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtTemperature.Text, out double celsius))
            {
                // Formula: F = 9/5 * C + 32
                double fahrenheit = (9.0 / 5.0) * celsius + 32;
                lblResult.Text = $"{celsius} °C is {fahrenheit:F2} °F";
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric Celsius temperature.", "Input Error");

            }
        }

        private void btnToCelsius_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtTemperature.Text, out double fahrenheit))
            {
                // Formula: C = 5/9 * (F - 32)
                double celsius = (5.0 / 9.0) * (fahrenheit - 32);
                lblResult.Text = $"{fahrenheit} °F is {celsius:F2} °C";
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric Fahrenheit temperature.", "Input Error");
            }
        }
    }
    }
