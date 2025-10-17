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
    public partial class CheckBox : Form
    {
        public CheckBox()
        {
            InitializeComponent();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            if (pepperoniCheckBox.Checked)
            {
                MessageBox.Show("You selected Pepperoni.");
            }
            if (cheeseCheckBox.Checked)
            {
                MessageBox.Show("You selected Cheese.");
            }
            if (anchoviesCheckBox.Checked)
            {
                MessageBox.Show("You selected Anchovies.");
            }


        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
