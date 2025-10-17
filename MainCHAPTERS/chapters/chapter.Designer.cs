namespace MainCHAPTERS
{
    partial class chapter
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
            SOMALIBTN = new PictureBox();
            USABTN = new PictureBox();
            SPAINBTN = new PictureBox();
            Resultlabel = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)SOMALIBTN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)USABTN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SPAINBTN).BeginInit();
            SuspendLayout();
            // 
            // SOMALIBTN
            // 
            SOMALIBTN.Image = Properties.Resources.flag2;
            SOMALIBTN.Location = new Point(22, 111);
            SOMALIBTN.Name = "SOMALIBTN";
            SOMALIBTN.Size = new Size(246, 184);
            SOMALIBTN.SizeMode = PictureBoxSizeMode.StretchImage;
            SOMALIBTN.TabIndex = 0;
            SOMALIBTN.TabStop = false;
            SOMALIBTN.Click += SOMALIBTN_Click;
            // 
            // USABTN
            // 
            USABTN.Image = Properties.Resources.flag_usa1;
            USABTN.Location = new Point(295, 111);
            USABTN.Name = "USABTN";
            USABTN.Size = new Size(229, 184);
            USABTN.SizeMode = PictureBoxSizeMode.StretchImage;
            USABTN.TabIndex = 1;
            USABTN.TabStop = false;
            USABTN.Click += USABTN_Click;
            // 
            // SPAINBTN
            // 
            SPAINBTN.Image = Properties.Resources.flag3;
            SPAINBTN.Location = new Point(544, 111);
            SPAINBTN.Name = "SPAINBTN";
            SPAINBTN.Size = new Size(236, 184);
            SPAINBTN.SizeMode = PictureBoxSizeMode.StretchImage;
            SPAINBTN.TabIndex = 2;
            SPAINBTN.TabStop = false;
            SPAINBTN.Click += SPAINBTN_Click;
            // 
            // Resultlabel
            // 
            Resultlabel.BackColor = Color.FromArgb(0, 192, 192);
            Resultlabel.BorderStyle = BorderStyle.FixedSingle;
            Resultlabel.Location = new Point(160, 317);
            Resultlabel.Name = "Resultlabel";
            Resultlabel.Size = new Size(404, 44);
            Resultlabel.TabIndex = 3;
            Resultlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Yellow;
            label2.Font = new Font("Century", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(232, 38);
            label2.Name = "label2";
            label2.Size = new Size(316, 27);
            label2.TabIndex = 4;
            label2.Text = "Select the flag i will say name";
            // 
            // chapter
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(Resultlabel);
            Controls.Add(SPAINBTN);
            Controls.Add(USABTN);
            Controls.Add(SOMALIBTN);
            Name = "chapter";
            Text = "chapter";
            ((System.ComponentModel.ISupportInitialize)SOMALIBTN).EndInit();
            ((System.ComponentModel.ISupportInitialize)USABTN).EndInit();
            ((System.ComponentModel.ISupportInitialize)SPAINBTN).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox SOMALIBTN;
        private PictureBox USABTN;
        private PictureBox SPAINBTN;
        private Label Resultlabel;
        private Label label2;
    }
}