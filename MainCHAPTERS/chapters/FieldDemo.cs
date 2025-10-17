using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace MainCHAPTERS
{
    public partial class FieldDemo : Form
    {
        public FieldDemo()
        {
            InitializeComponent();
        }

        private void showNameButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Name);
        }

        private void chrisButton_Click(object sender, EventArgs e)
        {
            Name = "Chris";
        }

        private void carmenButton_Click(object sender, EventArgs e)
        {
            Name = "Carmen";
        }
    }
}
