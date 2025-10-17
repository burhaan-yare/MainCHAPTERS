namespace MainCHAPTERS
{
    partial class Qualifier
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
            salaryTextBox = new TextBox();
            yearsTextBox = new TextBox();
            decisionLabel = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            CHeckbutton = new Button();
            Exitbutton = new Button();
            Clearbutton = new Button();
            SuspendLayout();
            // 
            // salaryTextBox
            // 
            salaryTextBox.Location = new Point(356, 57);
            salaryTextBox.Name = "salaryTextBox";
            salaryTextBox.Size = new Size(150, 31);
            salaryTextBox.TabIndex = 0;
            // 
            // yearsTextBox
            // 
            yearsTextBox.Location = new Point(356, 110);
            yearsTextBox.Name = "yearsTextBox";
            yearsTextBox.Size = new Size(150, 31);
            yearsTextBox.TabIndex = 1;
            // 
            // decisionLabel
            // 
            decisionLabel.BorderStyle = BorderStyle.FixedSingle;
            decisionLabel.Location = new Point(154, 245);
            decisionLabel.Name = "decisionLabel";
            decisionLabel.Size = new Size(330, 40);
            decisionLabel.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(145, 63);
            label1.Name = "label1";
            label1.Size = new Size(123, 25);
            label1.TabIndex = 3;
            label1.Text = "Annual Salary:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(145, 179);
            label2.Name = "label2";
            label2.Size = new Size(127, 25);
            label2.TabIndex = 4;
            label2.Text = "Load Decision:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(145, 110);
            label3.Name = "label3";
            label3.Size = new Size(166, 25);
            label3.TabIndex = 5;
            label3.Text = "Years at Curent Job:";
            // 
            // CHeckbutton
            // 
            CHeckbutton.Location = new Point(245, 354);
            CHeckbutton.Name = "CHeckbutton";
            CHeckbutton.Size = new Size(132, 68);
            CHeckbutton.TabIndex = 6;
            CHeckbutton.Text = "Check qualifications";
            CHeckbutton.UseVisualStyleBackColor = true;
            CHeckbutton.Click += CHeckbutton_Click;
            // 
            // Exitbutton
            // 
            Exitbutton.Location = new Point(555, 354);
            Exitbutton.Name = "Exitbutton";
            Exitbutton.Size = new Size(106, 45);
            Exitbutton.TabIndex = 7;
            Exitbutton.Text = "Exit";
            Exitbutton.UseVisualStyleBackColor = true;
            Exitbutton.Click += Exitbutton_Click;
            // 
            // Clearbutton
            // 
            Clearbutton.Location = new Point(434, 354);
            Clearbutton.Name = "Clearbutton";
            Clearbutton.Size = new Size(101, 45);
            Clearbutton.TabIndex = 8;
            Clearbutton.Text = "Clear";
            Clearbutton.UseVisualStyleBackColor = true;
            Clearbutton.Click += Clearbutton_Click;
            // 
            // Qualifier
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Clearbutton);
            Controls.Add(Exitbutton);
            Controls.Add(CHeckbutton);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(decisionLabel);
            Controls.Add(yearsTextBox);
            Controls.Add(salaryTextBox);
            Name = "Qualifier";
            Text = "Exit";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox salaryTextBox;
        private TextBox yearsTextBox;
        private Label decisionLabel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button CHeckbutton;
        private Button Exitbutton;
        private Button Clearbutton;
    }
}