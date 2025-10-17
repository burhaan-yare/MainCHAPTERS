namespace MainCHAPTERS
{
    partial class StadiumSeating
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
            lblRevenueA = new Label();
            lblRevenueB = new Label();
            txtClassA = new TextBox();
            txtClassC = new TextBox();
            txtClassB = new TextBox();
            lblTotal = new Label();
            lblRevenueC = new Label();
            lblClassA = new Label();
            lblClassC = new Label();
            lblClassB = new Label();
            btnCalculate = new Button();
            label1 = new Label();
            Exitbutton = new Button();
            Clearbutton = new Button();
            groupBox1 = new GroupBox();
            label2 = new Label();
            groupBox2 = new GroupBox();
            label3 = new Label();
            groupBox3 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // lblRevenueA
            // 
            lblRevenueA.BorderStyle = BorderStyle.FixedSingle;
            lblRevenueA.Location = new Point(68, 27);
            lblRevenueA.Name = "lblRevenueA";
            lblRevenueA.Size = new Size(208, 41);
            lblRevenueA.TabIndex = 0;
            // 
            // lblRevenueB
            // 
            lblRevenueB.BorderStyle = BorderStyle.FixedSingle;
            lblRevenueB.Location = new Point(68, 88);
            lblRevenueB.Name = "lblRevenueB";
            lblRevenueB.Size = new Size(208, 41);
            lblRevenueB.TabIndex = 1;
            lblRevenueB.Click += lblRevenueB_Click;
            // 
            // txtClassA
            // 
            txtClassA.Location = new Point(131, 37);
            txtClassA.Name = "txtClassA";
            txtClassA.Size = new Size(150, 31);
            txtClassA.TabIndex = 2;
            // 
            // txtClassC
            // 
            txtClassC.Location = new Point(131, 159);
            txtClassC.Name = "txtClassC";
            txtClassC.Size = new Size(150, 31);
            txtClassC.TabIndex = 3;
            // 
            // txtClassB
            // 
            txtClassB.Location = new Point(131, 98);
            txtClassB.Name = "txtClassB";
            txtClassB.Size = new Size(150, 31);
            txtClassB.TabIndex = 4;
            // 
            // lblTotal
            // 
            lblTotal.BorderStyle = BorderStyle.FixedSingle;
            lblTotal.Location = new Point(68, 216);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(208, 41);
            lblTotal.TabIndex = 5;
            lblTotal.Click += lblTotal_Click;
            // 
            // lblRevenueC
            // 
            lblRevenueC.BorderStyle = BorderStyle.FixedSingle;
            lblRevenueC.Location = new Point(68, 149);
            lblRevenueC.Name = "lblRevenueC";
            lblRevenueC.Size = new Size(208, 41);
            lblRevenueC.TabIndex = 6;
            lblRevenueC.Click += lblRevenueC_Click;
            // 
            // lblClassA
            // 
            lblClassA.AutoSize = true;
            lblClassA.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClassA.Location = new Point(13, 45);
            lblClassA.Name = "lblClassA";
            lblClassA.Size = new Size(73, 23);
            lblClassA.TabIndex = 7;
            lblClassA.Text = "ClassA";
            // 
            // lblClassC
            // 
            lblClassC.AutoSize = true;
            lblClassC.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClassC.Location = new Point(13, 167);
            lblClassC.Name = "lblClassC";
            lblClassC.Size = new Size(73, 23);
            lblClassC.TabIndex = 8;
            lblClassC.Text = "ClassC";
            // 
            // lblClassB
            // 
            lblClassB.AutoSize = true;
            lblClassB.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClassB.Location = new Point(13, 106);
            lblClassB.Name = "lblClassB";
            lblClassB.Size = new Size(73, 23);
            lblClassB.TabIndex = 9;
            lblClassB.Text = "ClassB";
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.Gray;
            btnCalculate.Location = new Point(93, 31);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(118, 81);
            btnCalculate.TabIndex = 10;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(255, 255, 192);
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Location = new Point(53, 9);
            label1.Name = "label1";
            label1.Size = new Size(337, 29);
            label1.TabIndex = 11;
            label1.Text = "Enter the number of ticketss old for each class";
            // 
            // Exitbutton
            // 
            Exitbutton.BackColor = Color.Gray;
            Exitbutton.Location = new Point(514, 31);
            Exitbutton.Name = "Exitbutton";
            Exitbutton.Size = new Size(118, 81);
            Exitbutton.TabIndex = 12;
            Exitbutton.Text = "Exit";
            Exitbutton.UseVisualStyleBackColor = false;
            Exitbutton.Click += Exitbutton_Click;
            // 
            // Clearbutton
            // 
            Clearbutton.BackColor = Color.Gray;
            Clearbutton.Location = new Point(305, 31);
            Clearbutton.Name = "Clearbutton";
            Clearbutton.Size = new Size(118, 81);
            Clearbutton.TabIndex = 13;
            Clearbutton.Text = "Clear";
            Clearbutton.UseVisualStyleBackColor = false;
            Clearbutton.Click += Clearbutton_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 255, 192);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(lblClassB);
            groupBox1.Controls.Add(lblClassC);
            groupBox1.Controls.Add(lblClassA);
            groupBox1.Controls.Add(txtClassB);
            groupBox1.Controls.Add(txtClassC);
            groupBox1.Controls.Add(txtClassA);
            groupBox1.Location = new Point(36, 72);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(354, 291);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(106, 25);
            label2.TabIndex = 16;
            label2.Text = "Tickets Sold";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(255, 255, 192);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(lblRevenueC);
            groupBox2.Controls.Add(lblTotal);
            groupBox2.Controls.Add(lblRevenueB);
            groupBox2.Controls.Add(lblRevenueA);
            groupBox2.Location = new Point(498, 72);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(307, 291);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 0);
            label3.Name = "label3";
            label3.Size = new Size(164, 25);
            label3.TabIndex = 17;
            label3.Text = "Revenue Generated";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.FromArgb(255, 255, 192);
            groupBox3.Controls.Add(Clearbutton);
            groupBox3.Controls.Add(Exitbutton);
            groupBox3.Controls.Add(btnCalculate);
            groupBox3.Location = new Point(75, 403);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(720, 136);
            groupBox3.TabIndex = 16;
            groupBox3.TabStop = false;
            groupBox3.Text = "groupBox3";
            // 
            // StadiumSeating
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(990, 644);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "StadiumSeating";
            Text = "StadiumSeating";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblRevenueA;
        private Label lblRevenueB;
        private TextBox txtClassA;
        private TextBox txtClassC;
        private TextBox txtClassB;
        private Label lblTotal;
        private Label lblRevenueC;
        private Label lblClassA;
        private Label lblClassC;
        private Label lblClassB;
        private Button btnCalculate;
        private Label label1;
        private Button Exitbutton;
        private Button Clearbutton;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label2;
        private Label label3;
        private GroupBox groupBox3;
    }
}