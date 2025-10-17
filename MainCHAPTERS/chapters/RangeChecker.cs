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
    public partial class RangeChecker : Form
    {
        public RangeChecker()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int number = int.Parse(inputTextBox.Text);
            if (number >= 1 && number <= 10)
            {
                MessageBox.Show("That number is acceptable.");

            }
            else
            {
                MessageBox.Show("That number is NOT acceptable.");
            }

        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
