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
    public partial class MuchInsurance : Form
    {
        public MuchInsurance()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double replacementCost;


            if (!double.TryParse(txtReplacement.Text, out replacementCost) || replacementCost <= 0)
            {
                MessageBox.Show("Please enter a valid positive number for the replacement cost.",
                                "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            double minInsurance = replacementCost * 0.8;


            lblResult.Text = $"Minimum insurance amount you should buy: {minInsurance:C2}";
        }

        private void Backbutton_Click(object sender, EventArgs e)
        {
            this .Close();
        }
    }
}
