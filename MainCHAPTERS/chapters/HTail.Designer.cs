namespace MainCHAPTERS
{
    partial class HTail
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
            TailpictureBox = new PictureBox();
            HeadpictureBox = new PictureBox();
            showtailbutton = new Button();
            showheadbutton = new Button();
            Exitbutton = new Button();
            ((System.ComponentModel.ISupportInitialize)TailpictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)HeadpictureBox).BeginInit();
            SuspendLayout();
            // 
            // TailpictureBox
            // 
            TailpictureBox.Image = Properties.Resources.tail;
            TailpictureBox.Location = new Point(355, 65);
            TailpictureBox.Name = "TailpictureBox";
            TailpictureBox.Size = new Size(142, 147);
            TailpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            TailpictureBox.TabIndex = 0;
            TailpictureBox.TabStop = false;
            TailpictureBox.Click += TailpictureBox_Click;
            // 
            // HeadpictureBox
            // 
            HeadpictureBox.Image = Properties.Resources.HEAD;
            HeadpictureBox.Location = new Point(117, 65);
            HeadpictureBox.Name = "HeadpictureBox";
            HeadpictureBox.Size = new Size(146, 147);
            HeadpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            HeadpictureBox.TabIndex = 1;
            HeadpictureBox.TabStop = false;
            HeadpictureBox.Click += HeadpictureBox_Click;
            // 
            // showtailbutton
            // 
            showtailbutton.BackColor = Color.FromArgb(0, 192, 192);
            showtailbutton.Location = new Point(384, 278);
            showtailbutton.Name = "showtailbutton";
            showtailbutton.Size = new Size(85, 68);
            showtailbutton.TabIndex = 2;
            showtailbutton.Text = "Show the Tail";
            showtailbutton.UseVisualStyleBackColor = false;
            showtailbutton.Click += showtailbutton_Click;
            // 
            // showheadbutton
            // 
            showheadbutton.BackColor = Color.FromArgb(0, 192, 192);
            showheadbutton.Location = new Point(131, 278);
            showheadbutton.Name = "showheadbutton";
            showheadbutton.Size = new Size(93, 68);
            showheadbutton.TabIndex = 3;
            showheadbutton.Text = "Show the Head";
            showheadbutton.UseVisualStyleBackColor = false;
            showheadbutton.Click += showheadbutton_Click;
            // 
            // Exitbutton
            // 
            Exitbutton.BackColor = Color.FromArgb(0, 192, 192);
            Exitbutton.Location = new Point(592, 278);
            Exitbutton.Name = "Exitbutton";
            Exitbutton.Size = new Size(85, 68);
            Exitbutton.TabIndex = 4;
            Exitbutton.Text = "&Exit";
            Exitbutton.UseVisualStyleBackColor = false;
            Exitbutton.Click += Exitbutton_Click;
            // 
            // HTail
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(800, 450);
            Controls.Add(Exitbutton);
            Controls.Add(showheadbutton);
            Controls.Add(showtailbutton);
            Controls.Add(HeadpictureBox);
            Controls.Add(TailpictureBox);
            Name = "HTail";
            Text = "HTail";
            ((System.ComponentModel.ISupportInitialize)TailpictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)HeadpictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox TailpictureBox;
        private PictureBox HeadpictureBox;
        private Button showtailbutton;
        private Button showheadbutton;
        private Button Exitbutton;
    }
}