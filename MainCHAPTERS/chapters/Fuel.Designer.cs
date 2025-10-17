namespace MainCHAPTERS
{
    partial class Fuel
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
            milesTextBox = new TextBox();
            gallonsTextBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            mpgLabel = new Label();
            label3 = new Label();
            calculateButton = new Button();
            exitButton = new Button();
            SuspendLayout();
            // 
            // milesTextBox
            // 
            milesTextBox.Location = new Point(361, 70);
            milesTextBox.Name = "milesTextBox";
            milesTextBox.Size = new Size(150, 31);
            milesTextBox.TabIndex = 0;
            // 
            // gallonsTextBox
            // 
            gallonsTextBox.Location = new Point(361, 137);
            gallonsTextBox.Name = "gallonsTextBox";
            gallonsTextBox.Size = new Size(150, 31);
            gallonsTextBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 73);
            label1.Name = "label1";
            label1.Size = new Size(261, 25);
            label1.TabIndex = 2;
            label1.Text = "Enter the number of Miles drive";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(98, 143);
            label2.Name = "label2";
            label2.Size = new Size(217, 25);
            label2.TabIndex = 3;
            label2.Text = "Enter of gallons gus used:";
            // 
            // mpgLabel
            // 
            mpgLabel.BorderStyle = BorderStyle.FixedSingle;
            mpgLabel.Location = new Point(361, 216);
            mpgLabel.Name = "mpgLabel";
            mpgLabel.Size = new Size(150, 33);
            mpgLabel.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(185, 224);
            label3.Name = "label3";
            label3.Size = new Size(130, 25);
            label3.TabIndex = 5;
            label3.Text = "Your cars MPG:";
            // 
            // calculateButton
            // 
            calculateButton.Location = new Point(179, 322);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(108, 58);
            calculateButton.TabIndex = 6;
            calculateButton.Text = "Calculate MPG";
            calculateButton.UseVisualStyleBackColor = true;
            calculateButton.Click += calculateButton_Click;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(428, 310);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(108, 58);
            exitButton.TabIndex = 7;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // Fuel
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(exitButton);
            Controls.Add(calculateButton);
            Controls.Add(label3);
            Controls.Add(mpgLabel);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(gallonsTextBox);
            Controls.Add(milesTextBox);
            Name = "Fuel";
            Text = "Fuel";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox milesTextBox;
        private TextBox gallonsTextBox;
        private Label label1;
        private Label label2;
        private Label mpgLabel;
        private Label label3;
        private Button calculateButton;
        private Button exitButton;
    }
}