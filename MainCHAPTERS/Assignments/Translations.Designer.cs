namespace MainCHAPTERS
{
    partial class Translations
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
            showlabel = new Label();
            sinisterlebel = new Label();
            lamediumbel = new Label();
            dexterlabel = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(195, 77);
            label1.Name = "label1";
            label1.Size = new Size(315, 28);
            label1.TabIndex = 0;
            label1.Text = "Select the word i will say mean";
            // 
            // showlabel
            // 
            showlabel.BackColor = Color.MintCream;
            showlabel.BorderStyle = BorderStyle.FixedSingle;
            showlabel.Location = new Point(195, 319);
            showlabel.Name = "showlabel";
            showlabel.Size = new Size(331, 47);
            showlabel.TabIndex = 1;
            showlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // sinisterlebel
            // 
            sinisterlebel.AutoSize = true;
            sinisterlebel.BackColor = Color.FromArgb(255, 192, 128);
            sinisterlebel.BorderStyle = BorderStyle.FixedSingle;
            sinisterlebel.Location = new Point(328, 202);
            sinisterlebel.Name = "sinisterlebel";
            sinisterlebel.Size = new Size(71, 27);
            sinisterlebel.TabIndex = 3;
            sinisterlebel.Text = "Sinister";
            sinisterlebel.Click += sinisterlebel_Click;
            // 
            // lamediumbel
            // 
            lamediumbel.AutoSize = true;
            lamediumbel.BackColor = Color.FromArgb(255, 192, 128);
            lamediumbel.BorderStyle = BorderStyle.FixedSingle;
            lamediumbel.Location = new Point(167, 202);
            lamediumbel.Name = "lamediumbel";
            lamediumbel.Size = new Size(80, 27);
            lamediumbel.TabIndex = 4;
            lamediumbel.Text = "Medium";
            lamediumbel.Click += lamediumbel_Click;
            // 
            // dexterlabel
            // 
            dexterlabel.AutoSize = true;
            dexterlabel.BackColor = Color.FromArgb(255, 192, 128);
            dexterlabel.BorderStyle = BorderStyle.FixedSingle;
            dexterlabel.Location = new Point(470, 202);
            dexterlabel.Name = "dexterlabel";
            dexterlabel.Size = new Size(65, 27);
            dexterlabel.TabIndex = 5;
            dexterlabel.Text = "Dexter";
            dexterlabel.Click += dexterlabel_Click;
            // 
            // Translations
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Teal;
            ClientSize = new Size(800, 450);
            Controls.Add(dexterlabel);
            Controls.Add(lamediumbel);
            Controls.Add(sinisterlebel);
            Controls.Add(showlabel);
            Controls.Add(label1);
            Name = "Translations";
            Text = "Translations";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label showlabel;
        private Label sinisterlebel;
        private Label lamediumbel;
        private Label dexterlabel;
    }
}