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
    public partial class SentenceBuilder : Form
    {
        public SentenceBuilder()
        {
            InitializeComponent();
        }
        private void AddWord(string word)
        {
            lblSentence.Text += word + " ";
        }
        private void lblSentence_Click(object sender, EventArgs e)
        {

        }

        private void btnThe_Click(object sender, EventArgs e)
        {
            AddWord("The");
        }

        private void btnCat_Click(object sender, EventArgs e)
        {
            AddWord("cat");
        }

        private void btnSat_Click(object sender, EventArgs e)
        {
            AddWord("sat");
        }

        private void btnMat_Click(object sender, EventArgs e)
        {
            AddWord("mat");
        }

        private void btnOn_Click(object sender, EventArgs e)
        {
            AddWord("on");
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            lblSentence.Text = "";
        }

        private void Exitbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPeriod_Click(object sender, EventArgs e)
        {
            AddWord(".");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            AddWord("Rese");
        }
    }
}
