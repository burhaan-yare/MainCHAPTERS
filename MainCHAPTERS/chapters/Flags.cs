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
    public partial class Flags : Form
    {
        public Flags()
        {
            InitializeComponent();
        }

        private void USApictureBox_Click(object sender, EventArgs e)
        {
            Showanswerlabel.Text = "USA";
        }

        private void SOMALIpictureBox_Click(object sender, EventArgs e)
        {
            Showanswerlabel.Text = "SOMAALIA";
        }

        private void SPAINpictureBox_Click(object sender, EventArgs e)
        {
            Showanswerlabel.Text = "SPAIN";
        }

        private void Backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
