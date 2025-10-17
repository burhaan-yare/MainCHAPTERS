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
    public partial class AddNumbers : Form
    {
        public AddNumbers()
        {
            InitializeComponent();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            int first, second, sum;
            if (int.TryParse(firstTextBox.Text, out first))
            {
                if (int.TryParse(secondTextBox.Text, out second))
                {
                    sum = first + second;
                    MessageBox.Show(sum.ToString());
                }
                else
                {
                    MessageBox.Show("The second TextBox contains invalid data.");
                }

            }
            else
            {
                MessageBox.Show("The first TextBox contains invalid data.");

            }
        }

        private void Backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}