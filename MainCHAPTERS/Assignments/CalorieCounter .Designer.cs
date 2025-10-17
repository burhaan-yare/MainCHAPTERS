namespace MainCHAPTERS
{
    partial class CalorieCounter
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
            picBanana = new PictureBox();
            lblBananaCal = new Label();
            picApple = new PictureBox();
            lblAppleCal = new Label();
            picOrange = new PictureBox();
            lblOrangeCal = new Label();
            picPear = new PictureBox();
            lblPearCal = new Label();
            btnReset = new Button();
            SHOWresultlabel = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)picBanana).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picApple).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picOrange).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPear).BeginInit();
            SuspendLayout();
            // 
            // picBanana
            // 
            picBanana.Image = Properties.Resources.banana1;
            picBanana.Location = new Point(58, 35);
            picBanana.Name = "picBanana";
            picBanana.Size = new Size(150, 75);
            picBanana.SizeMode = PictureBoxSizeMode.StretchImage;
            picBanana.TabIndex = 0;
            picBanana.TabStop = false;
            picBanana.Click += picBanana_Click;
            // 
            // lblBananaCal
            // 
            lblBananaCal.AutoSize = true;
            lblBananaCal.Location = new Point(77, 113);
            lblBananaCal.Name = "lblBananaCal";
            lblBananaCal.Size = new Size(104, 25);
            lblBananaCal.TabIndex = 1;
            lblBananaCal.Text = "115 Banana";
            // 
            // picApple
            // 
            picApple.Image = Properties.Resources.Apple1;
            picApple.Location = new Point(317, 35);
            picApple.Name = "picApple";
            picApple.Size = new Size(150, 75);
            picApple.SizeMode = PictureBoxSizeMode.StretchImage;
            picApple.TabIndex = 2;
            picApple.TabStop = false;
            picApple.Click += picApple_Click_1;
            // 
            // lblAppleCal
            // 
            lblAppleCal.AutoSize = true;
            lblAppleCal.Location = new Point(343, 113);
            lblAppleCal.Name = "lblAppleCal";
            lblAppleCal.Size = new Size(84, 25);
            lblAppleCal.TabIndex = 3;
            lblAppleCal.Text = "80 Apple";
            // 
            // picOrange
            // 
            picOrange.Image = Properties.Resources.orange1;
            picOrange.Location = new Point(58, 166);
            picOrange.Name = "picOrange";
            picOrange.Size = new Size(150, 75);
            picOrange.SizeMode = PictureBoxSizeMode.StretchImage;
            picOrange.TabIndex = 4;
            picOrange.TabStop = false;
            picOrange.Click += picOrange_Click;
            // 
            // lblOrangeCal
            // 
            lblOrangeCal.AutoSize = true;
            lblOrangeCal.Location = new Point(77, 244);
            lblOrangeCal.Name = "lblOrangeCal";
            lblOrangeCal.Size = new Size(96, 25);
            lblOrangeCal.TabIndex = 5;
            lblOrangeCal.Text = "90 Orange";
            // 
            // picPear
            // 
            picPear.Image = Properties.Resources.pear1;
            picPear.Location = new Point(317, 166);
            picPear.Name = "picPear";
            picPear.Size = new Size(150, 75);
            picPear.SizeMode = PictureBoxSizeMode.StretchImage;
            picPear.TabIndex = 6;
            picPear.TabStop = false;
            picPear.Click += picPear_Click;
            // 
            // lblPearCal
            // 
            lblPearCal.AutoSize = true;
            lblPearCal.Location = new Point(347, 244);
            lblPearCal.Name = "lblPearCal";
            lblPearCal.Size = new Size(80, 25);
            lblPearCal.TabIndex = 7;
            lblPearCal.Text = "120 Pear";
            // 
            // btnReset
            // 
            btnReset.Location = new Point(636, 292);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(112, 34);
            btnReset.TabIndex = 10;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // SHOWresultlabel
            // 
            SHOWresultlabel.BorderStyle = BorderStyle.FixedSingle;
            SHOWresultlabel.Location = new Point(596, 144);
            SHOWresultlabel.Name = "SHOWresultlabel";
            SHOWresultlabel.Size = new Size(152, 27);
            SHOWresultlabel.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(636, 85);
            label1.Name = "label1";
            label1.Size = new Size(58, 23);
            label1.TabIndex = 12;
            label1.Text = "Total";
            // 
            // CalorieCounter
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(SHOWresultlabel);
            Controls.Add(btnReset);
            Controls.Add(lblPearCal);
            Controls.Add(picPear);
            Controls.Add(lblOrangeCal);
            Controls.Add(picOrange);
            Controls.Add(lblAppleCal);
            Controls.Add(picApple);
            Controls.Add(lblBananaCal);
            Controls.Add(picBanana);
            Name = "CalorieCounter";
            Text = "CalorieCounter";
            ((System.ComponentModel.ISupportInitialize)picBanana).EndInit();
            ((System.ComponentModel.ISupportInitialize)picApple).EndInit();
            ((System.ComponentModel.ISupportInitialize)picOrange).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPear).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picBanana;
        private Label lblBananaCal;
        private PictureBox picApple;
        private Label lblAppleCal;
        private PictureBox picOrange;
        private Label lblOrangeCal;
        private PictureBox picPear;
        private Label lblPearCal;
        private Label lblTotalCalories;
        //private Label lblTotalCalories;
        private Button btnReset;
        private Label SHOWresultlabel;
        private Label label1;
    }
}