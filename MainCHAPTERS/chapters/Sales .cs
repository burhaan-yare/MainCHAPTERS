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
    public partial class Sales : Form
    {
        public Sales()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPurchase.Text, out double purchaseAmount) && purchaseAmount >= 0)
            {
                const double stateTaxRate = 0.04;
                const double countyTaxRate = 0.02;

                double stateTax = purchaseAmount * stateTaxRate;
                double countyTax = purchaseAmount * countyTaxRate;
                double totalTax = stateTax + countyTax;
                double totalSale = purchaseAmount + totalTax;

                // Display results formatted as currency
                lblPurchase.Text = $"Purchase Amount: {purchaseAmount:C2}";
                lblStateTax.Text = $"State Sales Tax (4%): {stateTax:C2}";
                lblCountyTax.Text = $"County Sales Tax (2%): {countyTax:C2}";
                lblTotalTax.Text = $"Total Sales Tax: {totalTax:C2}";
                lblTotalSale.Text = $"Total Sale Amount: {totalSale:C2}";
            }
            else
            {
                MessageBox.Show("Please enter a valid positive number for purchase amount.", "Input Error");
            }
        }
    }
}
