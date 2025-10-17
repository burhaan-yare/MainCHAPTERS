namespace MainCHAPTERS
{
    partial class Bisad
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
            Catpicture = new PictureBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)Catpicture).BeginInit();
            SuspendLayout();
            // 
            // Catpicture
            // 
            Catpicture.Image = Properties.Resources.cat22;
            Catpicture.Location = new Point(119, 64);
            Catpicture.Name = "Catpicture";
            Catpicture.Size = new Size(507, 356);
            Catpicture.SizeMode = PictureBoxSizeMode.StretchImage;
            Catpicture.TabIndex = 0;
            Catpicture.TabStop = false;
            Catpicture.Click += Catpicture_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.MediumPurple;
            label1.Font = new Font("Century", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(250, 18);
            label1.Name = "label1";
            label1.Size = new Size(234, 33);
            label1.TabIndex = 1;
            label1.Text = "Click the Picture";
            // 
            // Bisad
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(Catpicture);
            Name = "Bisad";
            Text = "Bisad";
            ((System.ComponentModel.ISupportInitialize)Catpicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Catpicture;
        private Label label1;
    }
}