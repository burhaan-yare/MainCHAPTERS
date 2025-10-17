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
    public partial class Translations : Form
    {
        public Translations()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lamediumbel_Click(object sender, EventArgs e)
        {
            showlabel.Text = "Center";
        }

        private void sinisterlebel_Click(object sender, EventArgs e)
        {
            showlabel.Text = "Left";
        }

        private void dexterlabel_Click(object sender, EventArgs e)
        {
            showlabel.Text = "Right";
        }
    }
}
