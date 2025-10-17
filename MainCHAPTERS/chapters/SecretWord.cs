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
    public partial class SecretWord : Form
    {
        public SecretWord()
        {
            InitializeComponent();
        }

        private void checkButton_Click(object sender, EventArgs e)
        {
            string secretWord = inputTextBox.Text;
            if (secretWord == "Ariel")
            {
                MessageBox.Show("That is the correct secret word.");
            }
            else
            {
                MessageBox.Show("Sorry, that is NOT the secret word.");
            }


            }
    }
}
