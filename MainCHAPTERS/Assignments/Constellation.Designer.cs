namespace MainCHAPTERS
{
    partial class Constellation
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
            CONSTELLATIONpictureBox = new PictureBox();
            BETELGEUSElabel = new Label();
            Alnitaklabel = new Label();
            Siphlabel = new Label();
            Alnilamlabel = new Label();
            Mintakalabel = new Label();
            RIGELlabel = new Label();
            Meissalabel = new Label();
            HideStarNamsbuttonShowStarNamsbutton = new Button();
            Exitbutton = new Button();
            showbtn = new Button();
            ((System.ComponentModel.ISupportInitialize)CONSTELLATIONpictureBox).BeginInit();
            SuspendLayout();
            // 
            // CONSTELLATIONpictureBox
            // 
            CONSTELLATIONpictureBox.Image = Properties.Resources.map;
            CONSTELLATIONpictureBox.Location = new Point(122, 21);
            CONSTELLATIONpictureBox.Name = "CONSTELLATIONpictureBox";
            CONSTELLATIONpictureBox.Size = new Size(503, 327);
            CONSTELLATIONpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            CONSTELLATIONpictureBox.TabIndex = 0;
            CONSTELLATIONpictureBox.TabStop = false;
            // 
            // BETELGEUSElabel
            // 
            BETELGEUSElabel.AutoSize = true;
            BETELGEUSElabel.Location = new Point(130, 29);
            BETELGEUSElabel.Name = "BETELGEUSElabel";
            BETELGEUSElabel.Size = new Size(97, 25);
            BETELGEUSElabel.TabIndex = 1;
            BETELGEUSElabel.Text = "Beletgeuse";
            BETELGEUSElabel.Click += BETELGEUSElabel_Click;
            // 
            // Alnitaklabel
            // 
            Alnitaklabel.AutoSize = true;
            Alnitaklabel.Location = new Point(183, 171);
            Alnitaklabel.Name = "Alnitaklabel";
            Alnitaklabel.Size = new Size(66, 25);
            Alnitaklabel.TabIndex = 3;
            Alnitaklabel.Text = "Alnitak";
            // 
            // Siphlabel
            // 
            Siphlabel.AutoSize = true;
            Siphlabel.Location = new Point(230, 301);
            Siphlabel.Name = "Siphlabel";
            Siphlabel.Size = new Size(47, 25);
            Siphlabel.TabIndex = 4;
            Siphlabel.Text = "Siph";
            // 
            // Alnilamlabel
            // 
            Alnilamlabel.AutoSize = true;
            Alnilamlabel.Location = new Point(328, 125);
            Alnilamlabel.Name = "Alnilamlabel";
            Alnilamlabel.Size = new Size(71, 25);
            Alnilamlabel.TabIndex = 5;
            Alnilamlabel.Text = "Alnilam";
            // 
            // Mintakalabel
            // 
            Mintakalabel.AutoSize = true;
            Mintakalabel.Location = new Point(477, 158);
            Mintakalabel.Name = "Mintakalabel";
            Mintakalabel.Size = new Size(75, 25);
            Mintakalabel.TabIndex = 6;
            Mintakalabel.Text = "Mintaka";
            // 
            // RIGELlabel
            // 
            RIGELlabel.AutoSize = true;
            RIGELlabel.Location = new Point(542, 245);
            RIGELlabel.Name = "RIGELlabel";
            RIGELlabel.Size = new Size(51, 25);
            RIGELlabel.TabIndex = 7;
            RIGELlabel.Text = "Rigel";
            // 
            // Meissalabel
            // 
            Meissalabel.AutoSize = true;
            Meissalabel.Location = new Point(464, 43);
            Meissalabel.Name = "Meissalabel";
            Meissalabel.Size = new Size(66, 25);
            Meissalabel.TabIndex = 8;
            Meissalabel.Text = "Meissa";
            Meissalabel.Click += Meissalabel_Click;
            // 
            // HideStarNamsbuttonShowStarNamsbutton
            // 
            HideStarNamsbuttonShowStarNamsbutton.BackColor = Color.FromArgb(0, 192, 192);
            HideStarNamsbuttonShowStarNamsbutton.Location = new Point(308, 369);
            HideStarNamsbuttonShowStarNamsbutton.Name = "HideStarNamsbuttonShowStarNamsbutton";
            HideStarNamsbuttonShowStarNamsbutton.Size = new Size(100, 60);
            HideStarNamsbuttonShowStarNamsbutton.TabIndex = 9;
            HideStarNamsbuttonShowStarNamsbutton.Text = "Hide Star Nams";
            HideStarNamsbuttonShowStarNamsbutton.UseVisualStyleBackColor = false;
            HideStarNamsbuttonShowStarNamsbutton.Click += HideStarNamsbuttonShowStarNamsbutton_Click;
            // 
            // Exitbutton
            // 
            Exitbutton.BackColor = Color.FromArgb(0, 192, 192);
            Exitbutton.Location = new Point(477, 369);
            Exitbutton.Name = "Exitbutton";
            Exitbutton.Size = new Size(97, 60);
            Exitbutton.TabIndex = 11;
            Exitbutton.Text = "Exit";
            Exitbutton.UseVisualStyleBackColor = false;
            Exitbutton.Click += Exitbutton_Click;
            // 
            // showbtn
            // 
            showbtn.BackColor = Color.FromArgb(0, 192, 192);
            showbtn.Location = new Point(147, 369);
            showbtn.Name = "showbtn";
            showbtn.Size = new Size(100, 60);
            showbtn.TabIndex = 12;
            showbtn.Text = "Show Star Nams";
            showbtn.UseVisualStyleBackColor = false;
            showbtn.Click += showbtn_Click;
            // 
            // Constellation
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(800, 450);
            Controls.Add(showbtn);
            Controls.Add(Exitbutton);
            Controls.Add(HideStarNamsbuttonShowStarNamsbutton);
            Controls.Add(Meissalabel);
            Controls.Add(RIGELlabel);
            Controls.Add(Mintakalabel);
            Controls.Add(Alnilamlabel);
            Controls.Add(Siphlabel);
            Controls.Add(Alnitaklabel);
            Controls.Add(BETELGEUSElabel);
            Controls.Add(CONSTELLATIONpictureBox);
            Name = "Constellation";
            Text = "Constellation";
            ((System.ComponentModel.ISupportInitialize)CONSTELLATIONpictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox CONSTELLATIONpictureBox;
        private Label BETELGEUSElabel;
        private Label label2;
        private Label Alnitaklabel;
        private Label Siphlabel;
        private Label Alnilamlabel;
        private Label Mintakalabel;
        private Label RIGELlabel;
        private Label Meissalabel;
        private Button HideStarNamsbuttonShowStarNamsbutton;
        private Button Exitbutton;
        private Button showbtn;
    }
}