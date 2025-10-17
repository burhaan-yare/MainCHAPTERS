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
    public partial class AutomobileCosts : Form
    {
        public AutomobileCosts()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

            // Declare variables for each expense
            double loan, insurance, gas, oil, tires, maintenance;

            // Try parsing each TextBox, with validation
            if (!double.TryParse(txtLoan.Text, out loan) || loan < 0 ||
                !double.TryParse(txtInsurance.Text, out insurance) || insurance < 0 ||
                !double.TryParse(txtGas.Text, out gas) || gas < 0 ||

                !double.TryParse(txtTires.Text, out tires) || tires < 0 ||
                !double.TryParse(txtMaintenance.Text, out maintenance) || maintenance < 0)
            {
                MessageBox.Show("Please enter valid non-negative numbers for all expenses.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Calculate totals
            double monthlyTotal = loan + insurance + gas + tires + maintenance;
            double annualTotal = monthlyTotal * 12;

            // Display results
            lblMonthlyTotal.Text = $"Total Monthly Cost: {monthlyTotal:C2}";
            lblAnnualTotal.Text = $"Total Annual Cost:  {annualTotal:C2}";
        }

        private void Backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
