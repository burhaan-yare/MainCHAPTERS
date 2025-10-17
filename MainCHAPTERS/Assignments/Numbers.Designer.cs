namespace MainCHAPTERS
{
    partial class Numbers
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
            ONEpictureBox = new PictureBox();
            TWOpictureBox = new PictureBox();
            THREEpictureBox = new PictureBox();
            FOURpictureBox = new PictureBox();
            FIVEpictureBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)ONEpictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TWOpictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)THREEpictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)FOURpictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)FIVEpictureBox).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(0, 192, 192);
            label1.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(266, 73);
            label1.Name = "label1";
            label1.Size = new Size(281, 28);
            label1.TabIndex = 0;
            label1.Text = "Select the number i wiil say";
            // 
            // ONEpictureBox
            // 
            ONEpictureBox.Image = Properties.Resources.one;
            ONEpictureBox.Location = new Point(176, 167);
            ONEpictureBox.Name = "ONEpictureBox";
            ONEpictureBox.Size = new Size(78, 69);
            ONEpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            ONEpictureBox.TabIndex = 1;
            ONEpictureBox.TabStop = false;
            ONEpictureBox.Click += ONEpictureBox_Click;
            // 
            // TWOpictureBox
            // 
            TWOpictureBox.Image = Properties.Resources._2;
            TWOpictureBox.Location = new Point(301, 167);
            TWOpictureBox.Name = "TWOpictureBox";
            TWOpictureBox.Size = new Size(78, 69);
            TWOpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            TWOpictureBox.TabIndex = 2;
            TWOpictureBox.TabStop = false;
            TWOpictureBox.Click += TWOpictureBox_Click;
            // 
            // THREEpictureBox
            // 
            THREEpictureBox.Image = Properties.Resources._3;
            THREEpictureBox.Location = new Point(434, 167);
            THREEpictureBox.Name = "THREEpictureBox";
            THREEpictureBox.Size = new Size(78, 69);
            THREEpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            THREEpictureBox.TabIndex = 3;
            THREEpictureBox.TabStop = false;
            THREEpictureBox.Click += THREEpictureBox_Click;
            // 
            // FOURpictureBox
            // 
            FOURpictureBox.Image = Properties.Resources._4;
            FOURpictureBox.Location = new Point(566, 167);
            FOURpictureBox.Name = "FOURpictureBox";
            FOURpictureBox.Size = new Size(78, 69);
            FOURpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            FOURpictureBox.TabIndex = 4;
            FOURpictureBox.TabStop = false;
            FOURpictureBox.Click += FOURpictureBox_Click;
            // 
            // FIVEpictureBox
            // 
            FIVEpictureBox.Image = Properties.Resources._5;
            FIVEpictureBox.Location = new Point(692, 167);
            FIVEpictureBox.Name = "FIVEpictureBox";
            FIVEpictureBox.Size = new Size(78, 69);
            FIVEpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            FIVEpictureBox.TabIndex = 5;
            FIVEpictureBox.TabStop = false;
            FIVEpictureBox.Click += FIVEpictureBox_Click;
            // 
            // Numbers
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(FIVEpictureBox);
            Controls.Add(FOURpictureBox);
            Controls.Add(THREEpictureBox);
            Controls.Add(TWOpictureBox);
            Controls.Add(ONEpictureBox);
            Controls.Add(label1);
            Name = "Numbers";
            Text = "Numbers";
            ((System.ComponentModel.ISupportInitialize)ONEpictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)TWOpictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)THREEpictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)FOURpictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)FIVEpictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox ONEpictureBox;
        private PictureBox TWOpictureBox;
        private PictureBox THREEpictureBox;
        private PictureBox FOURpictureBox;
        private PictureBox FIVEpictureBox;
    }
}