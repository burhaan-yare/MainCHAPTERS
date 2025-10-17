using System;
using System.Windows.Forms;

namespace MainCHAPTERS
{
    public partial class Grader : Form
    {
        public Grader()
        {
            InitializeComponent();
        }

        private void determineGradeButton_Click(object sender, EventArgs e)
        {
            double testScore;

            // Try to parse the input safely
            if (double.TryParse(testScoreTextBox.Text, out testScore))
            {
                if (testScore < 0 || testScore > 100)
                {
                    gradeLabel.Text = "Please enter a score between 0 and 100.";
                }
                else if (testScore < 60)
                {
                    gradeLabel.Text = "F";
                }
                else if (testScore < 70)
                {
                    gradeLabel.Text = "D";
                }
                else if (testScore < 80)
                {
                    gradeLabel.Text = "C";
                }
                else if (testScore < 90)
                {
                    gradeLabel.Text = "B";
                }
                else
                {
                    gradeLabel.Text = "A";
                }
            }
            else
            {
                gradeLabel.Text = "Invalid input. Please enter a numeric score.";
            }
        }
    }
}
