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
    public partial class HTail : Form
    {
        public HTail()
        {
            InitializeComponent();
        }

        private void showheadbutton_Click(object sender, EventArgs e)
        {
            HeadpictureBox.Visible = true;
            TailpictureBox.Visible = false;
        }

        private void TailpictureBox_Click(object sender, EventArgs e)
        {
            TailpictureBox.Visible = false;

        }

        private void HeadpictureBox_Click(object sender, EventArgs e)
        {

        }

        private void showtailbutton_Click(object sender, EventArgs e)
        {
            HeadpictureBox.Visible = false;
            TailpictureBox.Visible = true;
        }

        private void Exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
