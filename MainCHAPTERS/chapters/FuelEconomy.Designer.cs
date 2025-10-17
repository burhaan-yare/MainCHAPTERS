namespace MainCHAPTERS
{
    partial class FuelEconomy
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
            milesPromptLabel = new Label();
            outputDescriptionLabel = new Label();
            gallonsPromptLabel = new Label();
            mpgLabel = new Label();
            milesTextBox = new TextBox();
            gallonsTextBox = new TextBox();
            calculateButton = new Button();
            exitButton = new Button();
            SuspendLayout();
            // 
            // milesPromptLabel
            // 
            milesPromptLabel.AutoSize = true;
            milesPromptLabel.BackColor = Color.FromArgb(255, 192, 192);
            milesPromptLabel.Location = new Point(75, 90);
            milesPromptLabel.Name = "milesPromptLabel";
            milesPromptLabel.Size = new Size(261, 25);
            milesPromptLabel.TabIndex = 0;
            milesPromptLabel.Text = "Enter the number of miles drive";
            // 
            // outputDescriptionLabel
            // 
            outputDescriptionLabel.AutoSize = true;
            outputDescriptionLabel.BackColor = Color.FromArgb(255, 192, 192);
            outputDescriptionLabel.Location = new Point(75, 215);
            outputDescriptionLabel.Name = "outputDescriptionLabel";
            outputDescriptionLabel.Size = new Size(126, 25);
            outputDescriptionLabel.TabIndex = 1;
            outputDescriptionLabel.Text = "Your cars MPG";
            // 
            // gallonsPromptLabel
            // 
            gallonsPromptLabel.AutoSize = true;
            gallonsPromptLabel.BackColor = Color.FromArgb(255, 192, 192);
            gallonsPromptLabel.Location = new Point(75, 157);
            gallonsPromptLabel.Name = "gallonsPromptLabel";
            gallonsPromptLabel.Size = new Size(231, 25);
            gallonsPromptLabel.TabIndex = 2;
            gallonsPromptLabel.Text = "Enter the gallons of gas use";
            // 
            // mpgLabel
            // 
            mpgLabel.BackColor = Color.FromArgb(255, 192, 192);
            mpgLabel.BorderStyle = BorderStyle.FixedSingle;
            mpgLabel.ForeColor = SystemColors.MenuHighlight;
            mpgLabel.Location = new Point(373, 215);
            mpgLabel.Name = "mpgLabel";
            mpgLabel.Size = new Size(150, 36);
            mpgLabel.TabIndex = 3;
            mpgLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // milesTextBox
            // 
            milesTextBox.BackColor = Color.FromArgb(255, 192, 192);
            milesTextBox.Location = new Point(373, 90);
            milesTextBox.Name = "milesTextBox";
            milesTextBox.Size = new Size(150, 31);
            milesTextBox.TabIndex = 4;
            // 
            // gallonsTextBox
            // 
            gallonsTextBox.BackColor = Color.FromArgb(255, 192, 192);
            gallonsTextBox.Location = new Point(373, 157);
            gallonsTextBox.Name = "gallonsTextBox";
            gallonsTextBox.Size = new Size(150, 31);
            gallonsTextBox.TabIndex = 5;
            // 
            // calculateButton
            // 
            calculateButton.BackColor = Color.FromArgb(255, 192, 128);
            calculateButton.Location = new Point(196, 336);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(91, 58);
            calculateButton.TabIndex = 7;
            calculateButton.Text = "Calculate MPG";
            calculateButton.UseVisualStyleBackColor = false;
            calculateButton.Click += calculateButton_Click;
            // 
            // exitButton
            // 
            exitButton.BackColor = Color.FromArgb(255, 192, 128);
            exitButton.Location = new Point(373, 336);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(92, 61);
            exitButton.TabIndex = 8;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = false;
            exitButton.Click += exitButton_Click;
            // 
            // FuelEconomy
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleTurquoise;
            ClientSize = new Size(800, 450);
            Controls.Add(exitButton);
            Controls.Add(calculateButton);
            Controls.Add(gallonsTextBox);
            Controls.Add(milesTextBox);
            Controls.Add(mpgLabel);
            Controls.Add(gallonsPromptLabel);
            Controls.Add(outputDescriptionLabel);
            Controls.Add(milesPromptLabel);
            Name = "FuelEconomy";
            Text = "FuelEconomy";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label milesPromptLabel;
        private Label outputDescriptionLabel;
        private Label gallonsPromptLabel;
        private Label mpgLabel;
        private TextBox milesTextBox;
        private TextBox gallonsTextBox;
        private Button calculateButton;
        private Button exitButton;
    }
}