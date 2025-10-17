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
    public partial class Coffe : Form
    {
        public Coffe()
        {
            InitializeComponent();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void okButton_Click(object sender, EventArgs e)
        {
            string selectedDrink = "";

            if (radioButtonCoffee.Checked)
            {
                selectedDrink = "Coffee";
            }
            else if (radioButtonTea.Checked)
            {
                selectedDrink = "Tea";
            }
            else if (radioButtonSoftDrink.Checked)
            {
                selectedDrink = "Soft Drink";
            }

            MessageBox.Show("You selected: " + selectedDrink, "Selection");
        }
    }
}
