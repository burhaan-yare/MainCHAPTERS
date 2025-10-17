namespace MainCHAPTERS
{
    partial class ColorTheme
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
            colorGroupBox = new Label();
            yellowRadioButton = new System.Windows.Forms.RadioButton();
            redRadioButton = new System.Windows.Forms.RadioButton();
            whiteRadioButton = new System.Windows.Forms.RadioButton();
            normalRadioButton = new System.Windows.Forms.RadioButton();
            exitButton = new Button();
            GreenButton = new System.Windows.Forms.RadioButton();
            SuspendLayout();
            // 
            // colorGroupBox
            // 
            colorGroupBox.AutoSize = true;
            colorGroupBox.Font = new Font("Century", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            colorGroupBox.Location = new Point(147, 35);
            colorGroupBox.Name = "colorGroupBox";
            colorGroupBox.Size = new Size(282, 27);
            colorGroupBox.TabIndex = 0;
            colorGroupBox.Text = "Select a Background Color";
            // 
            // yellowRadioButton
            // 
            yellowRadioButton.AutoSize = true;
            yellowRadioButton.Location = new Point(234, 95);
            yellowRadioButton.Name = "yellowRadioButton";
            yellowRadioButton.Size = new Size(86, 29);
            yellowRadioButton.TabIndex = 1;
            yellowRadioButton.TabStop = true;
            yellowRadioButton.Text = "Yellow";
            yellowRadioButton.UseVisualStyleBackColor = true;
            yellowRadioButton.CheckedChanged += yellowRadioButton_CheckedChanged;
            // 
            // redRadioButton
            // 
            redRadioButton.AutoSize = true;
            redRadioButton.Location = new Point(237, 145);
            redRadioButton.Name = "redRadioButton";
            redRadioButton.Size = new Size(67, 29);
            redRadioButton.TabIndex = 2;
            redRadioButton.TabStop = true;
            redRadioButton.Text = "Red";
            redRadioButton.UseVisualStyleBackColor = true;
            redRadioButton.CheckedChanged += redRadioButton_CheckedChanged;
            // 
            // whiteRadioButton
            // 
            whiteRadioButton.AutoSize = true;
            whiteRadioButton.Location = new Point(237, 242);
            whiteRadioButton.Name = "whiteRadioButton";
            whiteRadioButton.Size = new Size(79, 29);
            whiteRadioButton.TabIndex = 3;
            whiteRadioButton.TabStop = true;
            whiteRadioButton.Text = "white";
            whiteRadioButton.UseVisualStyleBackColor = true;
            whiteRadioButton.CheckedChanged += whiteRadioButton_CheckedChanged;
            // 
            // normalRadioButton
            // 
            normalRadioButton.AutoSize = true;
            normalRadioButton.Location = new Point(235, 289);
            normalRadioButton.Name = "normalRadioButton";
            normalRadioButton.Size = new Size(159, 29);
            normalRadioButton.TabIndex = 4;
            normalRadioButton.TabStop = true;
            normalRadioButton.Text = "Back to Normal";
            normalRadioButton.UseVisualStyleBackColor = true;
            normalRadioButton.CheckedChanged += normalRadioButton_CheckedChanged;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(391, 343);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(112, 34);
            exitButton.TabIndex = 5;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // GreenButton
            // 
            GreenButton.AutoSize = true;
            GreenButton.Location = new Point(237, 197);
            GreenButton.Name = "GreenButton";
            GreenButton.Size = new Size(83, 29);
            GreenButton.TabIndex = 6;
            GreenButton.TabStop = true;
            GreenButton.Text = "Green";
            GreenButton.UseVisualStyleBackColor = true;
            GreenButton.CheckedChanged += GreenButton_CheckedChanged;
            // 
            // ColorTheme
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(654, 450);
            Controls.Add(GreenButton);
            Controls.Add(exitButton);
            Controls.Add(normalRadioButton);
            Controls.Add(whiteRadioButton);
            Controls.Add(redRadioButton);
            Controls.Add(yellowRadioButton);
            Controls.Add(colorGroupBox);
            Name = "ColorTheme";
            Text = "ColorTheme";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label colorGroupBox;
        private System.Windows.Forms.RadioButton yellowRadioButton;
        private System.Windows.Forms.RadioButton redRadioButton;
        private System.Windows.Forms.RadioButton whiteRadioButton;
        private System.Windows.Forms.RadioButton normalRadioButton;
        private Button exitButton;
        private System.Windows.Forms.RadioButton GreenButton;
    }
}