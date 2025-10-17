namespace MainCHAPTERS
{
    partial class TRANSLATION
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
            SOMALIbutton = new Button();
            ENGLISHbutton = new Button();
            ARABIbutton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 224, 192);
            label1.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(192, 0, 192);
            label1.Location = new Point(239, 67);
            label1.Name = "label1";
            label1.Size = new Size(301, 28);
            label1.TabIndex = 0;
            label1.Text = "Select the word i will say ";
            // 
            // Showanswerlabel
            // 
            Showanswerlabel.BackColor = Color.Silver;
            Showanswerlabel.BorderStyle = BorderStyle.FixedSingle;
            Showanswerlabel.Location = new Point(219, 193);
            Showanswerlabel.Name = "Showanswerlabel";
            Showanswerlabel.Size = new Size(332, 39);
            Showanswerlabel.TabIndex = 1;
            Showanswerlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SOMALIbutton
            // 
            SOMALIbutton.Location = new Point(124, 324);
            SOMALIbutton.Name = "SOMALIbutton";
            SOMALIbutton.Size = new Size(112, 34);
            SOMALIbutton.TabIndex = 2;
            SOMALIbutton.Text = "SOMALI";
            SOMALIbutton.UseVisualStyleBackColor = true;
            SOMALIbutton.Click += SOMALIbutton_Click;
            // 
            // ENGLISHbutton
            // 
            ENGLISHbutton.Location = new Point(322, 324);
            ENGLISHbutton.Name = "ENGLISHbutton";
            ENGLISHbutton.Size = new Size(112, 34);
            ENGLISHbutton.TabIndex = 3;
            ENGLISHbutton.Text = "ENGLISH";
            ENGLISHbutton.UseVisualStyleBackColor = true;
            ENGLISHbutton.Click += ENGLISHbutton_Click;
            // 
            // ARABIbutton
            // 
            ARABIbutton.Location = new Point(536, 324);
            ARABIbutton.Name = "ARABIbutton";
            ARABIbutton.Size = new Size(112, 34);
            ARABIbutton.TabIndex = 4;
            ARABIbutton.Text = "ARABI";
            ARABIbutton.UseVisualStyleBackColor = true;
            ARABIbutton.Click += ARABIbutton_Click;
            // 
            // TRANSLATION
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(800, 450);
            Controls.Add(ARABIbutton);
            Controls.Add(ENGLISHbutton);
            Controls.Add(SOMALIbutton);
            Controls.Add(Showanswerlabel);
            Controls.Add(label1);
            Name = "TRANSLATION";
            Text = "TRANSLATION";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label Showanswerlabel;
        private Button SOMALIbutton;
        private Button ENGLISHbutton;
        private Button ARABIbutton;
    }
}