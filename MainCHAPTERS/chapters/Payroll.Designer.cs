namespace MainCHAPTERS
{
    partial class Payroll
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
            hoursWorkedTextBox = new TextBox();
            hourlyPayRateTextBox = new TextBox();
            grossPayLabel = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            calculateButton = new Button();
            exitButton = new Button();
            clearButton = new Button();
            SuspendLayout();
            // 
            // hoursWorkedTextBox
            // 
            hoursWorkedTextBox.Location = new Point(309, 63);
            hoursWorkedTextBox.Name = "hoursWorkedTextBox";
            hoursWorkedTextBox.Size = new Size(150, 31);
            hoursWorkedTextBox.TabIndex = 0;
            // 
            // hourlyPayRateTextBox
            // 
            hourlyPayRateTextBox.Location = new Point(309, 122);
            hourlyPayRateTextBox.Name = "hourlyPayRateTextBox";
            hourlyPayRateTextBox.Size = new Size(150, 31);
            hourlyPayRateTextBox.TabIndex = 1;
            // 
            // grossPayLabel
            // 
            grossPayLabel.BorderStyle = BorderStyle.FixedSingle;
            grossPayLabel.Location = new Point(309, 183);
            grossPayLabel.Name = "grossPayLabel";
            grossPayLabel.Size = new Size(150, 32);
            grossPayLabel.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(192, 255, 192);
            label1.Location = new Point(139, 69);
            label1.Name = "label1";
            label1.Size = new Size(127, 25);
            label1.TabIndex = 3;
            label1.Text = "Hours Worked";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(192, 255, 192);
            label2.Location = new Point(139, 184);
            label2.Name = "label2";
            label2.Size = new Size(95, 25);
            label2.TabIndex = 4;
            label2.Text = "Gross pay:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(192, 255, 192);
            label3.Location = new Point(139, 122);
            label3.Name = "label3";
            label3.Size = new Size(131, 25);
            label3.TabIndex = 5;
            label3.Text = "Hourty py rate:";
            // 
            // calculateButton
            // 
            calculateButton.BackColor = Color.Gray;
            calculateButton.Location = new Point(239, 297);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(100, 66);
            calculateButton.TabIndex = 6;
            calculateButton.Text = "Calculate Gross pay";
            calculateButton.UseVisualStyleBackColor = false;
            calculateButton.Click += calculateButton_Click;
            // 
            // exitButton
            // 
            exitButton.BackColor = Color.Gray;
            exitButton.Location = new Point(389, 327);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(87, 36);
            exitButton.TabIndex = 7;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = false;
            exitButton.Click += exitButton_Click;
            // 
            // clearButton
            // 
            clearButton.BackColor = Color.Gray;
            clearButton.Location = new Point(389, 285);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(83, 36);
            clearButton.TabIndex = 8;
            clearButton.Text = "Clear";
            clearButton.UseVisualStyleBackColor = false;
            clearButton.Click += clearButton_Click;
            // 
            // Payroll
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(clearButton);
            Controls.Add(exitButton);
            Controls.Add(calculateButton);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(grossPayLabel);
            Controls.Add(hourlyPayRateTextBox);
            Controls.Add(hoursWorkedTextBox);
            Name = "Payroll";
            Text = "Payroll";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox hoursWorkedTextBox;
        private TextBox hourlyPayRateTextBox;
        private Label grossPayLabel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button calculateButton;
        private Button exitButton;
        private Button clearButton;
    }
}