namespace MainCHAPTERS
{
    partial class Cards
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
            SHOWanswerlabel = new Label();
            cardJpictureBox = new PictureBox();
            cardsLpictureBox = new PictureBox();
            Card2pictureBox = new PictureBox();
            cardApictureBox = new PictureBox();
            Card8pictureBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)cardJpictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cardsLpictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Card2pictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cardApictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Card8pictureBox).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.LavenderBlush;
            label1.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(192, 44);
            label1.Name = "label1";
            label1.Size = new Size(349, 28);
            label1.TabIndex = 0;
            label1.Text = "Select the card i will see its Names";
            // 
            // SHOWanswerlabel
            // 
            SHOWanswerlabel.BorderStyle = BorderStyle.FixedSingle;
            SHOWanswerlabel.Font = new Font("Century", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SHOWanswerlabel.Location = new Point(158, 350);
            SHOWanswerlabel.Name = "SHOWanswerlabel";
            SHOWanswerlabel.Size = new Size(417, 45);
            SHOWanswerlabel.TabIndex = 1;
            SHOWanswerlabel.TextAlign = ContentAlignment.MiddleCenter;
            SHOWanswerlabel.Click += SHOWanswerlabel_Click;
            // 
            // cardJpictureBox
            // 
            cardJpictureBox.Image = Properties.Resources._21;
            cardJpictureBox.Location = new Point(334, 113);
            cardJpictureBox.Name = "cardJpictureBox";
            cardJpictureBox.Size = new Size(118, 184);
            cardJpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            cardJpictureBox.TabIndex = 2;
            cardJpictureBox.TabStop = false;
            cardJpictureBox.Click += cardJpictureBox_Click;
            // 
            // cardsLpictureBox
            // 
            cardsLpictureBox.Image = Properties.Resources.jj;
            cardsLpictureBox.Location = new Point(485, 113);
            cardsLpictureBox.Name = "cardsLpictureBox";
            cardsLpictureBox.Size = new Size(124, 184);
            cardsLpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            cardsLpictureBox.TabIndex = 3;
            cardsLpictureBox.TabStop = false;
            cardsLpictureBox.Click += cardsLpictureBox_Click;
            // 
            // Card2pictureBox
            // 
            Card2pictureBox.Image = Properties.Resources.J;
            Card2pictureBox.Location = new Point(643, 113);
            Card2pictureBox.Name = "Card2pictureBox";
            Card2pictureBox.Size = new Size(113, 184);
            Card2pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            Card2pictureBox.TabIndex = 4;
            Card2pictureBox.TabStop = false;
            Card2pictureBox.Click += Card2pictureBox_Click;
            // 
            // cardApictureBox
            // 
            cardApictureBox.Image = Properties.Resources.A;
            cardApictureBox.Location = new Point(179, 113);
            cardApictureBox.Name = "cardApictureBox";
            cardApictureBox.Size = new Size(118, 184);
            cardApictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            cardApictureBox.TabIndex = 5;
            cardApictureBox.TabStop = false;
            cardApictureBox.Click += cardApictureBox_Click;
            // 
            // Card8pictureBox
            // 
            Card8pictureBox.Image = Properties.Resources._8;
            Card8pictureBox.Location = new Point(38, 113);
            Card8pictureBox.Name = "Card8pictureBox";
            Card8pictureBox.Size = new Size(118, 184);
            Card8pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            Card8pictureBox.TabIndex = 6;
            Card8pictureBox.TabStop = false;
            Card8pictureBox.Click += Card8pictureBox_Click;
            // 
            // Cards
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(800, 450);
            Controls.Add(Card8pictureBox);
            Controls.Add(cardApictureBox);
            Controls.Add(Card2pictureBox);
            Controls.Add(cardsLpictureBox);
            Controls.Add(cardJpictureBox);
            Controls.Add(SHOWanswerlabel);
            Controls.Add(label1);
            Name = "Cards";
            Text = "Cards";
            ((System.ComponentModel.ISupportInitialize)cardJpictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)cardsLpictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)Card2pictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)cardApictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)Card8pictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label SHOWanswerlabel;
        private PictureBox cardJpictureBox;
        private PictureBox cardsLpictureBox;
        private PictureBox Card2pictureBox;
        private PictureBox cardApictureBox;
        private PictureBox Card8pictureBox;
    }
}