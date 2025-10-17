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
    public partial class myformation : Form
    {
        public myformation()
        {
            InitializeComponent();
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Title = "Select Picture";
            dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                pictureBox.ImageLocation = dlg.FileName;
            }
        }

        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string id = txtID.Text;
            string address = txtAddress.Text;
            string university = txtUniversity.Text;

            lblOutput.Text = $"Name: {name}\nID: {id}\nAddress: {address}\nUniversity: {university}";
        }
    }
}
