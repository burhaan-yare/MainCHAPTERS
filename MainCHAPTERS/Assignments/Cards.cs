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
    public partial class Cards : Form
    {
        public Cards()
        {
            InitializeComponent();
        }

        private void SHOWanswerlabel_Click(object sender, EventArgs e)
        {

        }

        private void Card8pictureBox_Click(object sender, EventArgs e)
        {
            SHOWanswerlabel.Text = "card to 8";
        }

        private void cardApictureBox_Click(object sender, EventArgs e)
        {
            SHOWanswerlabel.Text = "card to A";
        }

        private void cardJpictureBox_Click(object sender, EventArgs e)
        {
            SHOWanswerlabel.Text = "card to 2";
        }

        private void cardsLpictureBox_Click(object sender, EventArgs e)
        {
            SHOWanswerlabel.Text = "card to J";
        }

        private void Card2pictureBox_Click(object sender, EventArgs e)
        {
            SHOWanswerlabel.Text = "card to club";
        }
    }
}
