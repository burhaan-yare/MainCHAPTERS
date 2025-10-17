namespace MainCHAPTERS
{
    partial class Grader
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            testScoreTextBox = new TextBox();
            label1 = new Label();
            gradeLabel = new Label();
            label2 = new Label();
            determineGradeButton = new Button();
            exitButton = new Button();
            SuspendLayout();
            // 
            // testScoreTextBox
            // 
            testScoreTextBox.Location = new Point(482, 71);
            testScoreTextBox.Name = "testScoreTextBox";
            testScoreTextBox.Size = new Size(150, 31);
            testScoreTextBox.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(218, 77);
            label1.Name = "label1";
            label1.Size = new Size(178, 25);
            label1.TabIndex = 1;
            label1.Text = "Enter your test score:";
            // 
            // gradeLabel
            // 
            gradeLabel.BorderStyle = BorderStyle.FixedSingle;
            gradeLabel.Location = new Point(482, 136);
            gradeLabel.Name = "gradeLabel";
            gradeLabel.Size = new Size(150, 34);
            gradeLabel.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(294, 137);
            label2.Name = "label2";
            label2.Size = new Size(102, 25);
            label2.TabIndex = 3;
            label2.Text = "Your grade:";
            // 
            // determineGradeButton
            // 
            determineGradeButton.BackColor = Color.Gray;
            determineGradeButton.Location = new Point(220, 292);
            determineGradeButton.Name = "determineGradeButton";
            determineGradeButton.Size = new Size(119, 61);
            determineGradeButton.TabIndex = 4;
            determineGradeButton.Text = "Determine Grade";
            determineGradeButton.UseVisualStyleBackColor = false;
            determineGradeButton.Click += determineGradeButton_Click;
            // 
            // exitButton
            // 
            exitButton.BackColor = Color.Gray;
            exitButton.Location = new Point(418, 292);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(112, 61);
            exitButton.TabIndex = 6;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = false;
            // 
            // Grader
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(exitButton);
            Controls.Add(determineGradeButton);
            Controls.Add(label2);
            Controls.Add(gradeLabel);
            Controls.Add(label1);
            Controls.Add(testScoreTextBox);
            Name = "Grader";
            Text = "Grader";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox testScoreTextBox;
        private Label label1;
        private Label gradeLabel;
        private Label label2;
        private Button determineGradeButton;
        private Button exitButton;
    }
}