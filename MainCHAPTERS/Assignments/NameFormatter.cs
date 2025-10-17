using System;
using System.Windows.Forms;

namespace MainCHAPTERS
{
    public partial class NameFormatter : Form
    {
        public NameFormatter()
        {
            InitializeComponent();
        }

        private void btnFormat1_Click(object sender, EventArgs e)
        {
            lblResult.Text = $"{txtTitle.Text} {txtFirstName.Text} {txtMiddleName.Text} {txtLastName.Text}";
        }

        private void btnFormat2_Click(object sender, EventArgs e)
        {
            lblResult.Text = $"{txtFirstName.Text} {txtMiddleName.Text} {txtLastName.Text}";
        }

        private void btnFormat3_Click(object sender, EventArgs e)
        {
            lblResult.Text = $"{txtFirstName.Text} {txtLastName.Text}";
        }

        private void btnFormat4_Click(object sender, EventArgs e)
        {
            lblResult.Text = $"{txtLastName.Text}, {txtFirstName.Text} {txtMiddleName.Text}, {txtTitle.Text}";
        }

        private void btnFormat5_Click(object sender, EventArgs e)
        {
            lblResult.Text = $"{txtLastName.Text}, {txtFirstName.Text} {txtMiddleName.Text}";
        }
    }
}
