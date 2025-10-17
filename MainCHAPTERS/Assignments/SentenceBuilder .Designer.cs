namespace MainCHAPTERS
{
    partial class SentenceBuilder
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
            btnThe = new Button();
            lblSentence = new Label();
            btnCat = new Button();
            btnSat = new Button();
            btnOn = new Button();
            btnMat = new Button();
            btnPeriod = new Button();
            Exitbtn = new Button();
            Clearbtn = new Button();
            SuspendLayout();
            // 
            // btnThe
            // 
            btnThe.BackColor = Color.Silver;
            btnThe.Location = new Point(406, 61);
            btnThe.Name = "btnThe";
            btnThe.Size = new Size(63, 43);
            btnThe.TabIndex = 0;
            btnThe.Text = "the";
            btnThe.UseVisualStyleBackColor = false;
            btnThe.Click += btnThe_Click;
            // 
            // lblSentence
            // 
            lblSentence.BackColor = Color.FromArgb(255, 192, 128);
            lblSentence.BorderStyle = BorderStyle.FixedSingle;
            lblSentence.Location = new Point(188, 245);
            lblSentence.Name = "lblSentence";
            lblSentence.Size = new Size(392, 39);
            lblSentence.TabIndex = 1;
            lblSentence.TextAlign = ContentAlignment.MiddleCenter;
            lblSentence.Click += lblSentence_Click;
            // 
            // btnCat
            // 
            btnCat.BackColor = Color.Silver;
            btnCat.Location = new Point(108, 61);
            btnCat.Name = "btnCat";
            btnCat.Size = new Size(61, 43);
            btnCat.TabIndex = 4;
            btnCat.Text = "cat";
            btnCat.UseVisualStyleBackColor = false;
            btnCat.Click += btnCat_Click;
            // 
            // btnSat
            // 
            btnSat.BackColor = Color.Silver;
            btnSat.Location = new Point(215, 61);
            btnSat.Name = "btnSat";
            btnSat.Size = new Size(61, 43);
            btnSat.TabIndex = 5;
            btnSat.Text = "sat";
            btnSat.UseVisualStyleBackColor = false;
            btnSat.Click += btnSat_Click;
            // 
            // btnOn
            // 
            btnOn.BackColor = Color.Silver;
            btnOn.Location = new Point(325, 61);
            btnOn.Name = "btnOn";
            btnOn.Size = new Size(61, 43);
            btnOn.TabIndex = 6;
            btnOn.Text = "on";
            btnOn.UseVisualStyleBackColor = false;
            btnOn.Click += btnOn_Click;
            // 
            // btnMat
            // 
            btnMat.BackColor = Color.Silver;
            btnMat.Location = new Point(499, 61);
            btnMat.Name = "btnMat";
            btnMat.Size = new Size(61, 43);
            btnMat.TabIndex = 7;
            btnMat.Text = "mat";
            btnMat.UseVisualStyleBackColor = false;
            btnMat.Click += btnMat_Click;
            // 
            // btnPeriod
            // 
            btnPeriod.BackColor = Color.Silver;
            btnPeriod.Location = new Point(592, 61);
            btnPeriod.Name = "btnPeriod";
            btnPeriod.Size = new Size(61, 43);
            btnPeriod.TabIndex = 8;
            btnPeriod.Text = ".";
            btnPeriod.UseVisualStyleBackColor = false;
            btnPeriod.Click += btnPeriod_Click;
            // 
            // Exitbtn
            // 
            Exitbtn.BackColor = Color.Silver;
            Exitbtn.Location = new Point(448, 385);
            Exitbtn.Name = "Exitbtn";
            Exitbtn.Size = new Size(112, 34);
            Exitbtn.TabIndex = 10;
            Exitbtn.Text = "Exit";
            Exitbtn.UseVisualStyleBackColor = false;
            Exitbtn.Click += Exitbtn_Click;
            // 
            // Clearbtn
            // 
            Clearbtn.BackColor = Color.Silver;
            Clearbtn.Location = new Point(231, 385);
            Clearbtn.Name = "Clearbtn";
            Clearbtn.Size = new Size(112, 34);
            Clearbtn.TabIndex = 11;
            Clearbtn.Text = "Clear";
            Clearbtn.UseVisualStyleBackColor = false;
            Clearbtn.Click += Clearbtn_Click;
            // 
            // SentenceBuilder
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(Clearbtn);
            Controls.Add(Exitbtn);
            Controls.Add(btnPeriod);
            Controls.Add(btnMat);
            Controls.Add(btnOn);
            Controls.Add(btnSat);
            Controls.Add(btnCat);
            Controls.Add(lblSentence);
            Controls.Add(btnThe);
            Name = "SentenceBuilder";
            Text = "SentenceBuilder";
            ResumeLayout(false);
        }

        #endregion

        private Button btnThe;
        private Label lblSentence;
        private Button btnCat;
        private Button btnSat;
        private Button btnOn;
        private Button btnMat;
        private Button btnPeriod;
        private Button Exitbtn;
        private Button Clearbtn;
    }
}