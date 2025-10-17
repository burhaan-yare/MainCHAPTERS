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
    public partial class Laap : Form
    {
        public Laap()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Calculatebutton_Click(object sender, EventArgs e)
        {
            decimal SAD;
            decimal Cshap;
            decimal JAVA;
            decimal MIS;
            decimal PROBABILITY;
            decimal NETWORK;
            decimal COMPUTER;
            decimal Total;
            decimal Avrage;


            SAD = decimal.Parse(sadtextBox.Text);
            Cshap = decimal.Parse(CshaptextBox.Text);
            JAVA = decimal.Parse(javatextBox.Text);
            MIS = decimal.Parse(mistextBox.Text);
            PROBABILITY = decimal.Parse(probabilitytextBox.Text);
            NETWORK = decimal.Parse(networktextBox.Text);
            COMPUTER = decimal.Parse(organizationtextBox.Text);
            Total = SAD + Cshap + JAVA + MIS + PROBABILITY + NETWORK + COMPUTER;
            Avrage = Total / 7;
            showaTOTALlabel.Text = Total.ToString();
            ShowAvragelabel.Text = Avrage.ToString("p0");
            if (SAD<0|| SAD>100 )
            {
                MessageBox.Show("Invalid number");
                sadtextBox.Text = "";
            }
            else if (Cshap < 0 || Cshap > 100)
            {
                MessageBox.Show("Invalid number");
                CshaptextBox.Text = "";
            }
            else if (JAVA < 0 || JAVA > 100)
            {
                MessageBox.Show("Invalid number");
                javatextBox.Text = "";
            }
            else if (MIS < 0 || MIS > 100)
            {
                MessageBox.Show("Invalid number");
                mistextBox.Text = "";
            }
            else if (PROBABILITY < 0 || PROBABILITY > 100)
            {
                MessageBox.Show("Invalid number");
                probabilitytextBox.Text = "";
            }
            else if (NETWORK < 0 || NETWORK > 100)
            {
                MessageBox.Show("Invalid number");
                networktextBox.Text = "";
            }
            else if (COMPUTER < 0 || COMPUTER > 100)
            {
                MessageBox.Show("Invalid number");
                organizationtextBox.Text = "";
            }

        }

        private void Clearbutton_Click(object sender, EventArgs e)
        {
            sadtextBox.Text = "";
            CshaptextBox.Text = "";
            javatextBox.Text = "";
            mistextBox.Text = "";
            probabilitytextBox.Text = "";
            networktextBox.Text = "";
            organizationtextBox.Text = "";
            showaTOTALlabel.Text = "";
            ShowAvragelabel.Text = "";
        }
    }
}
