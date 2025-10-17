namespace MainCHAPTERS
{
    partial class Languagetranslate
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
            button = new Button();
            Showanswerbutton = new Button();
            ARABIbutton = new Button();
            ENGLISHbutton = new Button();
            SOMAALIbutton = new Button();
            Exitbutton = new Button();
            SuspendLayout();
            // 
            // button
            // 
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button.Location = new Point(187, 57);
            button.Name = "button";
            button.Size = new Size(416, 51);
            button.TabIndex = 0;
            button.Text = "Select the languagei will  say";
            button.UseVisualStyleBackColor = true;
            // 
            // Showanswerbutton
            // 
            Showanswerbutton.BackColor = Color.Gray;
            Showanswerbutton.ForeColor = Color.FromArgb(128, 255, 255);
            Showanswerbutton.Location = new Point(187, 150);
            Showanswerbutton.Name = "Showanswerbutton";
            Showanswerbutton.Size = new Size(402, 54);
            Showanswerbutton.TabIndex = 1;
            Showanswerbutton.UseVisualStyleBackColor = false;
            // 
            // ARABIbutton
            // 
            ARABIbutton.BackColor = Color.FromArgb(255, 255, 128);
            ARABIbutton.Font = new Font("Century", 8F, FontStyle.Bold);
            ARABIbutton.Location = new Point(521, 271);
            ARABIbutton.Name = "ARABIbutton";
            ARABIbutton.Size = new Size(112, 34);
            ARABIbutton.TabIndex = 2;
            ARABIbutton.Text = "عربي";
            ARABIbutton.UseVisualStyleBackColor = false;
            ARABIbutton.Click += ARABIbutton_Click;
            // 
            // ENGLISHbutton
            // 
            ENGLISHbutton.BackColor = Color.FromArgb(255, 255, 128);
            ENGLISHbutton.Font = new Font("Century", 8F, FontStyle.Bold);
            ENGLISHbutton.Location = new Point(330, 271);
            ENGLISHbutton.Name = "ENGLISHbutton";
            ENGLISHbutton.Size = new Size(112, 34);
            ENGLISHbutton.TabIndex = 3;
            ENGLISHbutton.Text = "ENGLISH";
            ENGLISHbutton.UseVisualStyleBackColor = false;
            ENGLISHbutton.Click += ENGLISHbutton_Click;
            // 
            // SOMAALIbutton
            // 
            SOMAALIbutton.BackColor = Color.FromArgb(255, 255, 128);
            SOMAALIbutton.Font = new Font("Century", 8F, FontStyle.Bold);
            SOMAALIbutton.Location = new Point(144, 271);
            SOMAALIbutton.Name = "SOMAALIbutton";
            SOMAALIbutton.Size = new Size(112, 34);
            SOMAALIbutton.TabIndex = 4;
            SOMAALIbutton.Text = "SOMAALI";
            SOMAALIbutton.UseVisualStyleBackColor = false;
            SOMAALIbutton.Click += SOMAALIbutton_Click;
            // 
            // Exitbutton
            // 
            Exitbutton.BackColor = Color.FromArgb(255, 255, 128);
            Exitbutton.Font = new Font("Century", 8F, FontStyle.Bold);
            Exitbutton.Location = new Point(330, 348);
            Exitbutton.Name = "Exitbutton";
            Exitbutton.Size = new Size(112, 34);
            Exitbutton.TabIndex = 5;
            Exitbutton.Text = "&Exit";
            Exitbutton.UseVisualStyleBackColor = false;
            Exitbutton.Click += Exitbutton_Click;
            // 
            // Languagetranslate
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(Exitbutton);
            Controls.Add(SOMAALIbutton);
            Controls.Add(ENGLISHbutton);
            Controls.Add(ARABIbutton);
            Controls.Add(Showanswerbutton);
            Controls.Add(button);
            Name = "Languagetranslate";
            Text = "Languagetranslate";
            ResumeLayout(false);
        }

        #endregion

        private Button button;
        private Button Showanswerbutton;
        private Button ARABIbutton;
        private Button ENGLISHbutton;
        private Button SOMAALIbutton;
        private Button Exitbutton;
    }
}