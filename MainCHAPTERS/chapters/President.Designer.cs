namespace MainCHAPTERS
{
    partial class President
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
            presidentlabel = new Label();
            SHOWanswerbutton = new Button();
            Backbutton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(114, 76);
            label1.Name = "label1";
            label1.Size = new Size(438, 28);
            label1.TabIndex = 0;
            label1.Text = "What Formet President is know for as";
            // 
            // presidentlabel
            // 
            presidentlabel.BorderStyle = BorderStyle.FixedSingle;
            presidentlabel.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            presidentlabel.ForeColor = Color.FromArgb(0, 192, 192);
            presidentlabel.Location = new Point(114, 196);
            presidentlabel.Name = "presidentlabel";
            presidentlabel.Size = new Size(438, 43);
            presidentlabel.TabIndex = 1;
            presidentlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SHOWanswerbutton
            // 
            SHOWanswerbutton.BackColor = Color.Silver;
            SHOWanswerbutton.Location = new Point(179, 310);
            SHOWanswerbutton.Name = "SHOWanswerbutton";
            SHOWanswerbutton.Size = new Size(100, 60);
            SHOWanswerbutton.TabIndex = 2;
            SHOWanswerbutton.Text = "Show the Answer";
            SHOWanswerbutton.UseVisualStyleBackColor = false;
            SHOWanswerbutton.Click += SHOWanswerbutton_Click;
            // 
            // Backbutton
            // 
            Backbutton.BackColor = Color.Silver;
            Backbutton.Location = new Point(345, 310);
            Backbutton.Name = "Backbutton";
            Backbutton.Size = new Size(100, 60);
            Backbutton.TabIndex = 3;
            Backbutton.Text = "Back Button";
            Backbutton.UseVisualStyleBackColor = false;
            Backbutton.Click += Backbutton_Click;
            // 
            // President
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(800, 450);
            Controls.Add(Backbutton);
            Controls.Add(SHOWanswerbutton);
            Controls.Add(presidentlabel);
            Controls.Add(label1);
            Name = "President";
            Text = "President";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label presidentlabel;
        private Button SHOWanswerbutton;
        private Button Backbutton;
    }
}