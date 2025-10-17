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
    public partial class subjects : Form
    {
        public subjects()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {

                double javaMarks = double.Parse(txtJava.Text);
                double sadMarks = double.Parse(txtSAD.Text);


                if (javaMarks < 0 || javaMarks > 100 || sadMarks < 0 || sadMarks > 100)
                {
                    MessageBox.Show("Please enter marks between 0 and 100");
                    return;
                }


                double total = javaMarks + sadMarks;
                double average = total / 2;


                lblTotal.Text = "Total: " + total;
                lblAverage.Text = "Average: " + average;


                string rank;

                if (average >= 90)
                    rank = "A+";
                else if (average >= 80)
                    rank = "A";
                else if (average >= 70)
                    rank = "B";
                else if (average >= 60)
                    rank = "C";
                else if (average >= 50)
                    rank = "D";
                else
                    rank = "F";

                lblRank.Text = "Rank: " + rank;
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers for marks.");
            }
        }

        private void BACKbutton_Click(object sender, EventArgs e)
        {
            this .Close();
        }
    }
}
