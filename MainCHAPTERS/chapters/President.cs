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
    public partial class President : Form
    {
        public President()
        {
            InitializeComponent();
        }

        private void SHOWanswerbutton_Click(object sender, EventArgs e)
        {
            presidentlabel.Text = "Mohamed Abdulahi Farmajo";
        }

        private void Backbutton_Click(object sender, EventArgs e)
        {
            this .Close();  
        }
    }
}
