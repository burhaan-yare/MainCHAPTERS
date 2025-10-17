namespace MainCHAPTERS
{
    partial class SecretWord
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
            inputTextBox = new TextBox();
            label1 = new Label();
            checkButton = new Button();
            exitButton = new Button();
            SuspendLayout();
            // 
            // inputTextBox
            // 
            inputTextBox.Location = new Point(299, 214);
            inputTextBox.Name = "inputTextBox";
            inputTextBox.Size = new Size(150, 31);
            inputTextBox.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(248, 123);
            label1.Name = "label1";
            label1.Size = new Size(240, 27);
            label1.TabIndex = 1;
            label1.Text = "Enter the Select Word";
            // 
            // checkButton
            // 
            checkButton.BackColor = Color.Gray;
            checkButton.Location = new Point(228, 306);
            checkButton.Name = "checkButton";
            checkButton.Size = new Size(106, 63);
            checkButton.TabIndex = 2;
            checkButton.Text = "Check the Word";
            checkButton.UseVisualStyleBackColor = false;
            checkButton.Click += checkButton_Click;
            // 
            // exitButton
            // 
            exitButton.BackColor = Color.Gray;
            exitButton.Location = new Point(436, 306);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(105, 63);
            exitButton.TabIndex = 3;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = false;
            // 
            // SecretWord
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(800, 450);
            Controls.Add(exitButton);
            Controls.Add(checkButton);
            Controls.Add(label1);
            Controls.Add(inputTextBox);
            Name = "SecretWord";
            Text = "SecretWord";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox inputTextBox;
        private Label label1;
        private Button checkButton;
        private Button exitButton;
    }
}