namespace MainCHAPTERS
{
    partial class picture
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
            SHOWlabel = new Label();
            mypicture = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)mypicture).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(264, 34);
            label1.Name = "label1";
            label1.Size = new Size(200, 28);
            label1.TabIndex = 0;
            label1.Text = "Click the picture";
            // 
            // SHOWlabel
            // 
            SHOWlabel.BackColor = Color.Gray;
            SHOWlabel.BorderStyle = BorderStyle.FixedSingle;
            SHOWlabel.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SHOWlabel.ForeColor = Color.FromArgb(255, 255, 128);
            SHOWlabel.Location = new Point(244, 349);
            SHOWlabel.Name = "SHOWlabel";
            SHOWlabel.Size = new Size(261, 31);
            SHOWlabel.TabIndex = 1;
            // 
            // mypicture
            // 
            mypicture.Image = Properties.Resources.way;
            mypicture.Location = new Point(274, 110);
            mypicture.Name = "mypicture";
            mypicture.Size = new Size(190, 201);
            mypicture.SizeMode = PictureBoxSizeMode.StretchImage;
            mypicture.TabIndex = 2;
            mypicture.TabStop = false;
            mypicture.Click += mypicture_Click;
            // 
            // picture
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(800, 450);
            Controls.Add(mypicture);
            Controls.Add(SHOWlabel);
            Controls.Add(label1);
            ForeColor = Color.Yellow;
            Name = "picture";
            Text = "picture";
            ((System.ComponentModel.ISupportInitialize)mypicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label SHOWlabel;
        private PictureBox mypicture;
    }
}