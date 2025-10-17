namespace MainCHAPTERS
{
    partial class RangeChecker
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
            label1 = new Label();
            checkButton = new Button();
            inputTextBox = new TextBox();
            exitButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(167, 92);
            label1.Name = "label1";
            label1.Size = new Size(425, 23);
            label1.TabIndex = 0;
            label1.Text = "Enter an integer in the range of 1through10:";
            // 
            // checkButton
            // 
            checkButton.BackColor = Color.Gray;
            checkButton.Location = new Point(265, 326);
            checkButton.Name = "checkButton";
            checkButton.Size = new Size(106, 63);
            checkButton.TabIndex = 1;
            checkButton.Text = "Check Value";
            checkButton.UseVisualStyleBackColor = false;
            checkButton.Click += button1_Click;
            // 
            // inputTextBox
            // 
            inputTextBox.Location = new Point(313, 188);
            inputTextBox.Name = "inputTextBox";
            inputTextBox.Size = new Size(150, 31);
            inputTextBox.TabIndex = 2;
            // 
            // exitButton
            // 
            exitButton.BackColor = Color.Gray;
            exitButton.Location = new Point(434, 326);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(99, 63);
            exitButton.TabIndex = 3;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = false;
            exitButton.Click += exitButton_Click;
            // 
            // RangeChecker
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(exitButton);
            Controls.Add(inputTextBox);
            Controls.Add(checkButton);
            Controls.Add(label1);
            Name = "RangeChecker";
            Text = "RangeChecker";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button checkButton;
        private TextBox inputTextBox;
        private Button exitButton;
    }
}