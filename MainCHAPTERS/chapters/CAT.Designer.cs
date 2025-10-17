namespace MainCHAPTERS
{
    partial class CAT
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
            CATpictureBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)CATpictureBox).BeginInit();
            SuspendLayout();
            // 
            // CATpictureBox
            // 
            CATpictureBox.Image = Properties.Resources.cat;
            CATpictureBox.Location = new Point(254, 81);
            CATpictureBox.Name = "CATpictureBox";
            CATpictureBox.Size = new Size(230, 293);
            CATpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            CATpictureBox.TabIndex = 0;
            CATpictureBox.TabStop = false;
            CATpictureBox.Click += CATpictureBox_Click;
            // 
            // CAT
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Olive;
            ClientSize = new Size(800, 450);
            Controls.Add(CATpictureBox);
            Name = "CAT";
            Text = "CAT";
            ((System.ComponentModel.ISupportInitialize)CATpictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox CATpictureBox;
    }
}