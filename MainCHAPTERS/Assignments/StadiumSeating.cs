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
    public partial class StadiumSeating : Form
    {
        public StadiumSeating()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            const decimal PRICE_A = 15m;
            const decimal PRICE_B = 12m;
            const decimal PRICE_C = 9m;

            // Variables to hold number of tickets sold
            int ticketsA, ticketsB, ticketsC;

            // Input validation
            if (!int.TryParse(txtClassA.Text, out ticketsA) || ticketsA < 0)
            {
                MessageBox.Show("Please enter a valid non-negative number for Class A tickets.");
                return;
            }

            if (!int.TryParse(txtClassB.Text, out ticketsB) || ticketsB < 0)
            {
                MessageBox.Show("Please enter a valid non-negative number for Class B tickets.");
                return;
            }

            if (!int.TryParse(txtClassC.Text, out ticketsC) || ticketsC < 0)
            {
                MessageBox.Show("Please enter a valid non-negative number for Class C tickets.");
                return;
            }

            // Revenue calculations
            decimal revenueA = ticketsA * PRICE_A;
            decimal revenueB = ticketsB * PRICE_B;
            decimal revenueC = ticketsC * PRICE_C;
            decimal totalRevenue = revenueA + revenueB + revenueC;

            // Display results
            lblRevenueA.Text = $"Revenue from Class A: {revenueA:C}";
            lblRevenueB.Text = $"Revenue from Class B: {revenueB:C}";
            lblRevenueC.Text = $"Revenue from Class C: {revenueC:C}";
            lblTotal.Text = $"Total Revenue: {totalRevenue:C}";
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Clearbutton_Click(object sender, EventArgs e)
        {
            //lblRevenueA.Visible = false;
            btnCalculate.Text = "";

        }

        private void Exitbutton_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void lblRevenueB_Click(object sender, EventArgs e)
        {
            lblRevenueB.Text = "";
        }

        private void lblRevenueC_Click(object sender, EventArgs e)
        {
            lblRevenueC.Text = "";
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {
            lblTotal.Text = "";
        }
    }
}
