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
    public partial class Languagetranslate : Form
    {
        public Languagetranslate()
        {
            InitializeComponent();
        }

        private void SOMAALIbutton_Click(object sender, EventArgs e)
        {
            Showanswerbutton.Text = "Subax wanagsan";
        }

        private void ENGLISHbutton_Click(object sender, EventArgs e)
        {
            Showanswerbutton.Text = "Good morning.";
        }

        private void ARABIbutton_Click(object sender, EventArgs e)
        {
            Showanswerbutton.Text = "صباح الخير";
        }

        private void Exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
