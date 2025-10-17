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
    public partial class TESTname : Form
    {
        public TESTname()
        {
            InitializeComponent();
        }

        private void Readinputbutton_Click(object sender, EventArgs e)
        {
            Outputlabel.Text = NametextBox.Text;
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this .Close();
        }
    }
}
