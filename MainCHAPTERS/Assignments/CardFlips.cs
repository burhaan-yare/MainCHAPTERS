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
    public partial class CardFlips : Form
    {
        public CardFlips()
        {
            InitializeComponent();
        }

        private void showfacebtn_Click(object sender, EventArgs e)
        {
            facepictureBox.Visible = true;
            backpictureBox.Visible = false;
        }

        private void facepictureBox_Click(object sender, EventArgs e)
        {

        }

        private void showbackbtn_Click(object sender, EventArgs e)
        {
            facepictureBox.Visible = false;
            backpictureBox.Visible = true;
        }
    }
}
