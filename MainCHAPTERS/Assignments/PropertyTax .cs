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
    public partial class Property_Tax : Form
    {
        public Property_Tax()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            const double TAX_RATE = 0.64; 

            double propertyValue;

            
            if (!double.TryParse(txtPropertyValue.Text, out propertyValue) || propertyValue <= 0)
            {
                MessageBox.Show("Please enter a valid, positive property value.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            double tax = (propertyValue / 100) * TAX_RATE;

            lblTaxOutput.Text = $"Property Tax: {tax:C2}";
        }
    }
}
