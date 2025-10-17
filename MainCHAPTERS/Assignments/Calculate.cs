using System;
using System.Windows.Forms;

namespace MainCHAPTERS
{
    public partial class Calculate : Form
    {
        public Calculate()
        {
            InitializeComponent();
        }

        // ✅ Correct method to get a number from a TextBox
        private double GetNumber(TextBox textBox)
        {
            if (double.TryParse(textBox.Text, out double value))
                return value;
            else
                throw new Exception("Please enter a valid number.");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = GetNumber(txtNumber1);
                double num2 = GetNumber(txtNumber2);
                double result = num1 + num2;
                lblResult.Text = "Sum = " + result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = GetNumber(txtNumber1);
                double num2 = GetNumber(txtNumber2);
                double result = num1 * num2;
                lblResult.Text = "Multiplication = " + result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = GetNumber(txtNumber1);
                double num2 = GetNumber(txtNumber2);

                if (num2 == 0)
                {
                    MessageBox.Show("Cannot divide by zero.");
                    return;
                }

                double result = num1 / num2;
                lblResult.Text = "Division = " + result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
