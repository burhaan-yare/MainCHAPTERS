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
    public partial class Constellation : Form
    {
        public Constellation()
        {
            InitializeComponent();
        }

        private void BETELGEUSElabel_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void showbtn_Click(object sender, EventArgs e)
        {
            BETELGEUSElabel.Visible = true;
            Meissalabel.Visible = true;
            Alnilamlabel.Visible = true;
            Alnitaklabel.Visible = true;
            Siphlabel.Visible = true;
            RIGELlabel.Visible = true;
            Mintakalabel.Visible = true;
        }

        private void Meissalabel_Click(object sender, EventArgs e)
        {

        }

        private void HideStarNamsbuttonShowStarNamsbutton_Click(object sender, EventArgs e)
        {
            BETELGEUSElabel.Visible = false;
            Meissalabel.Visible = false;
            Alnilamlabel.Visible = false;
            Alnitaklabel.Visible = false;
            Siphlabel.Visible = false;
            RIGELlabel.Visible = false;
            Mintakalabel.Visible = false;
        }

        private void Exitbutton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
