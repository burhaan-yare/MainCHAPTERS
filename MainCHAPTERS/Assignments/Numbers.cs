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
    public partial class Numbers : Form
    {
        public Numbers()
        {
            InitializeComponent();
        }

        private void ONEpictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("One");
        }

        private void TWOpictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Two");
        }

        private void THREEpictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Three");
        }

        private void FOURpictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Four");
        }

        private void FIVEpictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Five");
        }
    }
}
