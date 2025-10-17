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
    public partial class Cookie : Form
    {
        public Cookie()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

            int cookiesEaten;
            const int caloriesPerCookie = 75;


            if (!int.TryParse(txtCookiesEaten.Text, out cookiesEaten) || cookiesEaten < 0)
            {
                MessageBox.Show("Please enter a valid non-negative number of cookies.",
                                "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            int totalCalories = cookiesEaten * caloriesPerCookie;


            lblResult.Text = $"Total calories consumed: {totalCalories:N0}";
        }

        private void Backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
