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
    public partial class FoodChange : Form
    {
        public FoodChange()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtFoodCharge.Text, out double foodCharge))
            {
               
                double tip = foodCharge * 0.15;
                double tax = foodCharge * 0.07;
                double total = foodCharge + tip + tax;

               
                label.Text = "Tip: " + tip.ToString("C2");
                lblTax.Text = "Tax: " + tax.ToString("C2");
                labelTotal.Text = "Total: " + total.ToString("C2");
            }
            else
            {
                MessageBox.Show("Please enter a valid number for the food charge.", "Input Error");
            }
        }
    }
}
