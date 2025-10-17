namespace MainCHAPTERS
{
    partial class subjects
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
            lblJava = new Label();
            txtJava = new TextBox();
            lblSAD = new Label();
            txtSAD = new TextBox();
            btnCalculate = new Button();
            lblTotal = new Label();
            lblAverage = new Label();
            lblRank = new Label();
            BACKbutton = new Button();
            SuspendLayout();
            // 
            // lblJava
            // 
            lblJava.AutoSize = true;
            lblJava.BackColor = Color.FromArgb(0, 192, 192);
            lblJava.Location = new Point(151, 71);
            lblJava.Name = "lblJava";
            lblJava.Size = new Size(51, 25);
            lblJava.TabIndex = 0;
            lblJava.Text = "JAVA";
            // 
            // txtJava
            // 
            txtJava.BackColor = Color.FromArgb(192, 255, 192);
            txtJava.Location = new Point(297, 68);
            txtJava.Name = "txtJava";
            txtJava.Size = new Size(150, 31);
            txtJava.TabIndex = 1;
            // 
            // lblSAD
            // 
            lblSAD.AutoSize = true;
            lblSAD.BackColor = Color.FromArgb(0, 192, 192);
            lblSAD.Location = new Point(151, 132);
            lblSAD.Name = "lblSAD";
            lblSAD.Size = new Size(47, 25);
            lblSAD.TabIndex = 2;
            lblSAD.Text = "SAD";
            // 
            // txtSAD
            // 
            txtSAD.BackColor = Color.FromArgb(192, 255, 192);
            txtSAD.Location = new Point(297, 129);
            txtSAD.Name = "txtSAD";
            txtSAD.Size = new Size(150, 31);
            txtSAD.TabIndex = 3;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.Gray;
            btnCalculate.Location = new Point(600, 117);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(102, 54);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.FromArgb(0, 192, 192);
            lblTotal.Location = new Point(153, 195);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(49, 25);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "Total";
            // 
            // lblAverage
            // 
            lblAverage.AutoSize = true;
            lblAverage.BackColor = Color.FromArgb(0, 192, 192);
            lblAverage.Location = new Point(153, 250);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new Size(77, 25);
            lblAverage.TabIndex = 6;
            lblAverage.Text = "Average";
            // 
            // lblRank
            // 
            lblRank.AutoSize = true;
            lblRank.BackColor = Color.FromArgb(0, 192, 192);
            lblRank.Location = new Point(153, 307);
            lblRank.Name = "lblRank";
            lblRank.Size = new Size(51, 25);
            lblRank.TabIndex = 7;
            lblRank.Text = "Rank";
            // 
            // BACKbutton
            // 
            BACKbutton.BackColor = Color.Gray;
            BACKbutton.Location = new Point(600, 208);
            BACKbutton.Name = "BACKbutton";
            BACKbutton.Size = new Size(102, 54);
            BACKbutton.TabIndex = 8;
            BACKbutton.Text = "Back";
            BACKbutton.UseVisualStyleBackColor = false;
            BACKbutton.Click += BACKbutton_Click;
            // 
            // subjects
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(BACKbutton);
            Controls.Add(lblRank);
            Controls.Add(lblAverage);
            Controls.Add(lblTotal);
            Controls.Add(btnCalculate);
            Controls.Add(txtSAD);
            Controls.Add(lblSAD);
            Controls.Add(txtJava);
            Controls.Add(lblJava);
            Name = "subjects";
            Text = "subjects";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJava;
        private TextBox txtJava;
        private Label lblSAD;
        private TextBox txtSAD;
        private Button btnCalculate;
        private Label lblTotal;
        private Label lblAverage;
        private Label lblRank;
        private Button BACKbutton;
    }
}