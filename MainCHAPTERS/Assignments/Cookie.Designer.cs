namespace MainCHAPTERS
{
    partial class Cookie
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
            lblPrompt = new Label();
            txtCookiesEaten = new TextBox();
            btnCalculate = new Button();
            lblResult = new Label();
            Backbutton = new Button();
            SuspendLayout();
            // 
            // lblPrompt
            // 
            lblPrompt.AutoSize = true;
            lblPrompt.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrompt.Location = new Point(100, 94);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(291, 23);
            lblPrompt.TabIndex = 0;
            lblPrompt.Text = "How many cookies did you eat";
            // 
            // txtCookiesEaten
            // 
            txtCookiesEaten.BackColor = Color.FromArgb(255, 224, 192);
            txtCookiesEaten.Location = new Point(430, 94);
            txtCookiesEaten.Name = "txtCookiesEaten";
            txtCookiesEaten.Size = new Size(150, 31);
            txtCookiesEaten.TabIndex = 1;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.Silver;
            btnCalculate.Location = new Point(267, 305);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(112, 34);
            btnCalculate.TabIndex = 2;
            btnCalculate.Text = "Calculate Calories";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.FromArgb(192, 255, 192);
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(192, 205);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(301, 37);
            lblResult.TabIndex = 3;
            // 
            // Backbutton
            // 
            Backbutton.BackColor = Color.Silver;
            Backbutton.Location = new Point(458, 305);
            Backbutton.Name = "Backbutton";
            Backbutton.Size = new Size(112, 34);
            Backbutton.TabIndex = 4;
            Backbutton.Text = "Back";
            Backbutton.UseVisualStyleBackColor = false;
            Backbutton.Click += Backbutton_Click;
            // 
            // Cookie
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(Backbutton);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(txtCookiesEaten);
            Controls.Add(lblPrompt);
            Name = "Cookie";
            Text = "Cookie";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPrompt;
        private TextBox txtCookiesEaten;
        private Button btnCalculate;
        private Label lblResult;
        private Button Backbutton;
    }
}