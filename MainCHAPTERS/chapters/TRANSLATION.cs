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
    public partial class TRANSLATION : Form
    {
        public TRANSLATION()
        {
            InitializeComponent();
        }

        private void SOMALIbutton_Click(object sender, EventArgs e)
        {
            Showanswerlabel.Text = "HAA";
        }

        private void ENGLISHbutton_Click(object sender, EventArgs e)
        {
            Showanswerlabel.Text = "YES";
        }

        private void ARABIbutton_Click(object sender, EventArgs e)
        {
            Showanswerlabel.Text = "نعم";
        }
    }
}
