namespace MainCHAPTERS
{
    partial class Flags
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
            Showanswerlabel = new Label();
            SPAINpictureBox = new PictureBox();
            USApictureBox = new PictureBox();
            SOMALIpictureBox = new PictureBox();
            Backbutton = new Button();
            ((System.ComponentModel.ISupportInitialize)SPAINpictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)USApictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SOMALIpictureBox).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(128, 64, 64);
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(268, 51);
            label1.Name = "label1";
            label1.Size = new Size(238, 28);
            label1.TabIndex = 0;
            label1.Text = "Select the flag i will say";
            // 
            // Showanswerlabel
            // 
            Showanswerlabel.BackColor = Color.FromArgb(128, 64, 64);
            Showanswerlabel.BorderStyle = BorderStyle.FixedSingle;
            Showanswerlabel.Font = new Font("Century", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Showanswerlabel.ForeColor = SystemColors.ButtonHighlight;
            Showanswerlabel.Location = new Point(180, 332);
            Showanswerlabel.Name = "Showanswerlabel";
            Showanswerlabel.Size = new Size(417, 54);
            Showanswerlabel.TabIndex = 1;
            Showanswerlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SPAINpictureBox
            // 
            SPAINpictureBox.Image = Properties.Resources.flag1;
            SPAINpictureBox.Location = new Point(549, 121);
            SPAINpictureBox.Name = "SPAINpictureBox";
            SPAINpictureBox.Size = new Size(236, 170);
            SPAINpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            SPAINpictureBox.TabIndex = 2;
            SPAINpictureBox.TabStop = false;
            SPAINpictureBox.Click += SPAINpictureBox_Click;
            // 
            // USApictureBox
            // 
            USApictureBox.Image = Properties.Resources.flag_usa;
            USApictureBox.Location = new Point(292, 121);
            USApictureBox.Name = "USApictureBox";
            USApictureBox.Size = new Size(242, 170);
            USApictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            USApictureBox.TabIndex = 3;
            USApictureBox.TabStop = false;
            USApictureBox.Click += USApictureBox_Click;
            // 
            // SOMALIpictureBox
            // 
            SOMALIpictureBox.Image = Properties.Resources.flag;
            SOMALIpictureBox.Location = new Point(26, 121);
            SOMALIpictureBox.Name = "SOMALIpictureBox";
            SOMALIpictureBox.Size = new Size(247, 170);
            SOMALIpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            SOMALIpictureBox.TabIndex = 4;
            SOMALIpictureBox.TabStop = false;
            SOMALIpictureBox.Click += SOMALIpictureBox_Click;
            // 
            // Backbutton
            // 
            Backbutton.Location = new Point(336, 404);
            Backbutton.Name = "Backbutton";
            Backbutton.Size = new Size(135, 34);
            Backbutton.TabIndex = 5;
            Backbutton.Text = "Back button";
            Backbutton.UseVisualStyleBackColor = true;
            Backbutton.Click += Backbutton_Click;
            // 
            // Flags
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 255, 255);
            ClientSize = new Size(800, 450);
            Controls.Add(Backbutton);
            Controls.Add(SOMALIpictureBox);
            Controls.Add(USApictureBox);
            Controls.Add(SPAINpictureBox);
            Controls.Add(Showanswerlabel);
            Controls.Add(label1);
            Name = "Flags";
            Text = "Flags";
            ((System.ComponentModel.ISupportInitialize)SPAINpictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)USApictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)SOMALIpictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label Showanswerlabel;
        private PictureBox SPAINpictureBox;
        private PictureBox USApictureBox;
        private PictureBox SOMALIpictureBox;
        private Button Backbutton;
    }
}