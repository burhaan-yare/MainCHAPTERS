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
    public partial class chapter : Form
    {
        public chapter()
        {
            InitializeComponent();
        }

        private void SOMALIBTN_Click(object sender, EventArgs e)
        {
            Resultlabel.Text = "SPAIN FLAG";
        }

        private void USABTN_Click(object sender, EventArgs e)
        {
            Resultlabel.Text = "USA FLAG";
        }

        private void SPAINBTN_Click(object sender, EventArgs e)
        {
            Resultlabel.Text = "SOMALIA FLAG";
        }
    }
}
