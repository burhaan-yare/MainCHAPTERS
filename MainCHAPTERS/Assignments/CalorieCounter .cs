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
    public partial class CalorieCounter : Form
    {
        int total = 0;

        public CalorieCounter()
        {


            InitializeComponent();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            total = 0;
            SHOWresultlabel.Text = "0";
        }

        private void lblTotalCalories_Click(object sender, EventArgs e)
        {

        }

        private void picApple_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalCalories_Click_1(object sender, EventArgs e)
        {

           
        }

        private void picPear_Click(object sender, EventArgs e)
        {
            total += 120;
            SHOWresultlabel.Text = total.ToString();
        }

        private void picApple_Click_1(object sender, EventArgs e)
        {
            total += 80;
            SHOWresultlabel.Text = total.ToString();
        }

        private void picBanana_Click(object sender, EventArgs e)
        {
            total += 115;
            SHOWresultlabel.Text = total.ToString();
        }

        private void picOrange_Click(object sender, EventArgs e)
        {
            total += 90;
            SHOWresultlabel.Text = total.ToString();
        }

       
    }


}

