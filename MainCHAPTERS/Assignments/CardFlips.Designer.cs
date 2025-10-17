namespace MainCHAPTERS
{
    partial class CardFlips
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
            showbackbtn = new Button();
            showfacebtn = new Button();
            facepictureBox = new PictureBox();
            backpictureBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)facepictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)backpictureBox).BeginInit();
            SuspendLayout();
            // 
            // showbackbtn
            // 
            showbackbtn.Location = new Point(379, 269);
            showbackbtn.Name = "showbackbtn";
            showbackbtn.Size = new Size(97, 61);
            showbackbtn.TabIndex = 0;
            showbackbtn.Text = "Show the card back";
            showbackbtn.UseVisualStyleBackColor = true;
            showbackbtn.Click += showbackbtn_Click;
            // 
            // showfacebtn
            // 
            showfacebtn.Location = new Point(193, 269);
            showfacebtn.Name = "showfacebtn";
            showfacebtn.Size = new Size(98, 61);
            showfacebtn.TabIndex = 1;
            showfacebtn.Text = "Show the card face";
            showfacebtn.UseVisualStyleBackColor = true;
            showfacebtn.Click += showfacebtn_Click;
            // 
            // facepictureBox
            // 
            facepictureBox.Image = Properties.Resources.face;
            facepictureBox.Location = new Point(186, 68);
            facepictureBox.Name = "facepictureBox";
            facepictureBox.Size = new Size(105, 164);
            facepictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            facepictureBox.TabIndex = 2;
            facepictureBox.TabStop = false;
            facepictureBox.Click += facepictureBox_Click;
            // 
            // backpictureBox
            // 
            backpictureBox.Image = Properties.Resources.back;
            backpictureBox.Location = new Point(379, 68);
            backpictureBox.Name = "backpictureBox";
            backpictureBox.Size = new Size(97, 164);
            backpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            backpictureBox.TabIndex = 3;
            backpictureBox.TabStop = false;
            // 
            // CardFlips
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CadetBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(backpictureBox);
            Controls.Add(facepictureBox);
            Controls.Add(showfacebtn);
            Controls.Add(showbackbtn);
            Name = "CardFlips";
            Text = "CardFlips";
            ((System.ComponentModel.ISupportInitialize)facepictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)backpictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button showbackbtn;
        private Button showfacebtn;
        private PictureBox facepictureBox;
        private PictureBox backpictureBox;
    }
}