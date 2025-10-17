using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MainCHAPTERS
{
    public partial class login : Form
    {

        private const string AllowedEmail = "burhan@gmail.com";
        private const string AllowedPassword = "12345";

        public login()
        {
            InitializeComponent();
        }

        
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

           
            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

           
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid Email",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your password.", "Missing Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            
            if (email.Equals(AllowedEmail, StringComparison.OrdinalIgnoreCase) &&
                password == AllowedPassword)
            {
               
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

               
                this.Hide();
               
                this.Show();
                return;
            }

           
            MessageBox.Show("Email or password incorrect.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Exitbutton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
           
        }
    }
}
