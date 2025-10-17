namespace MainCHAPTERS
{
    partial class TESTname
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
            label2 = new Label();
            Outputlabel = new Label();
            NametextBox = new TextBox();
            Readinputbutton = new Button();
            exitbutton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century", 10F);
            label1.Location = new Point(113, 120);
            label1.Name = "label1";
            label1.Size = new Size(174, 23);
            label1.TabIndex = 0;
            label1.Text = "Enter your name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century", 10F);
            label2.Location = new Point(113, 171);
            label2.Name = "label2";
            label2.Size = new Size(131, 23);
            label2.TabIndex = 1;
            label2.Text = "Your entered";
            // 
            // Outputlabel
            // 
            Outputlabel.BorderStyle = BorderStyle.FixedSingle;
            Outputlabel.Font = new Font("Century", 10F);
            Outputlabel.Location = new Point(344, 170);
            Outputlabel.Name = "Outputlabel";
            Outputlabel.Size = new Size(150, 36);
            Outputlabel.TabIndex = 2;
            // 
            // NametextBox
            // 
            NametextBox.Location = new Point(344, 120);
            NametextBox.Name = "NametextBox";
            NametextBox.Size = new Size(150, 31);
            NametextBox.TabIndex = 3;
            // 
            // Readinputbutton
            // 
            Readinputbutton.BackColor = Color.Silver;
            Readinputbutton.Location = new Point(113, 275);
            Readinputbutton.Name = "Readinputbutton";
            Readinputbutton.Size = new Size(112, 34);
            Readinputbutton.TabIndex = 4;
            Readinputbutton.Text = "Read input";
            Readinputbutton.UseVisualStyleBackColor = false;
            Readinputbutton.Click += Readinputbutton_Click;
            // 
            // exitbutton
            // 
            exitbutton.BackColor = Color.Silver;
            exitbutton.Location = new Point(288, 275);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(112, 34);
            exitbutton.TabIndex = 5;
            exitbutton.Text = "Exit";
            exitbutton.UseVisualStyleBackColor = false;
            exitbutton.Click += exitbutton_Click;
            // 
            // TESTname
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(exitbutton);
            Controls.Add(Readinputbutton);
            Controls.Add(NametextBox);
            Controls.Add(Outputlabel);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "TESTname";
            Text = "TESTname";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label Outputlabel;
        private TextBox NametextBox;
        private Button Readinputbutton;
        private Button exitbutton;
    }
}