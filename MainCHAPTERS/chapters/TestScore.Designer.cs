namespace MainCHAPTERS
{
    partial class TestScore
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
            test1TextBox = new TextBox();
            test3TextBox = new TextBox();
            test2TextBox = new TextBox();
            averageLabel = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            calculateButton = new Button();
            clearButton = new Button();
            exitButton = new Button();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // test1TextBox
            // 
            test1TextBox.Location = new Point(182, 18);
            test1TextBox.Name = "test1TextBox";
            test1TextBox.Size = new Size(150, 31);
            test1TextBox.TabIndex = 0;
            // 
            // test3TextBox
            // 
            test3TextBox.Location = new Point(182, 146);
            test3TextBox.Name = "test3TextBox";
            test3TextBox.Size = new Size(150, 31);
            test3TextBox.TabIndex = 1;
            // 
            // test2TextBox
            // 
            test2TextBox.Location = new Point(182, 83);
            test2TextBox.Name = "test2TextBox";
            test2TextBox.Size = new Size(150, 31);
            test2TextBox.TabIndex = 2;
            // 
            // averageLabel
            // 
            averageLabel.BorderStyle = BorderStyle.FixedSingle;
            averageLabel.Location = new Point(182, 218);
            averageLabel.Name = "averageLabel";
            averageLabel.Size = new Size(150, 35);
            averageLabel.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 24);
            label1.Name = "label1";
            label1.Size = new Size(117, 25);
            label1.TabIndex = 4;
            label1.Text = "Test Score #1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 219);
            label2.Name = "label2";
            label2.Size = new Size(77, 25);
            label2.TabIndex = 5;
            label2.Text = "Average";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 152);
            label3.Name = "label3";
            label3.Size = new Size(117, 25);
            label3.TabIndex = 6;
            label3.Text = "Test Score #3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 86);
            label4.Name = "label4";
            label4.Size = new Size(117, 25);
            label4.TabIndex = 7;
            label4.Text = "Test Score #2";
            // 
            // calculateButton
            // 
            calculateButton.BackColor = Color.DarkGray;
            calculateButton.Location = new Point(133, 406);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(101, 64);
            calculateButton.TabIndex = 8;
            calculateButton.Text = "Calculate Average";
            calculateButton.UseVisualStyleBackColor = false;
            calculateButton.Click += calculateButton_Click;
            // 
            // clearButton
            // 
            clearButton.BackColor = SystemColors.ButtonShadow;
            clearButton.Location = new Point(323, 406);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(94, 35);
            clearButton.TabIndex = 9;
            clearButton.Text = "Clear";
            clearButton.UseVisualStyleBackColor = false;
            clearButton.Click += clearButton_Click;
            // 
            // exitButton
            // 
            exitButton.BackColor = SystemColors.ButtonShadow;
            exitButton.Location = new Point(317, 447);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(100, 32);
            exitButton.TabIndex = 10;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = false;
            exitButton.Click += exitButton_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(224, 224, 224);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(averageLabel);
            groupBox1.Controls.Add(test2TextBox);
            groupBox1.Controls.Add(test3TextBox);
            groupBox1.Controls.Add(test1TextBox);
            groupBox1.Location = new Point(110, 51);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(370, 307);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Enter three Test Score";
            // 
            // TestScore
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(800, 504);
            Controls.Add(groupBox1);
            Controls.Add(exitButton);
            Controls.Add(clearButton);
            Controls.Add(calculateButton);
            Name = "TestScore";
            Text = "TestScore";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox test1TextBox;
        private TextBox test3TextBox;
        private TextBox test2TextBox;
        private Label averageLabel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button calculateButton;
        private Button clearButton;
        private Button exitButton;
        private GroupBox groupBox1;
    }
}