namespace MainCHAPTERS
{
    partial class MuchInsurance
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
            btnCalculate = new Button();
            txtReplacement = new TextBox();
            lblResult = new Label();
            Backbutton = new Button();
            SuspendLayout();
            // 
            // lblPrompt
            // 
            lblPrompt.AutoSize = true;
            lblPrompt.Location = new Point(78, 91);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(294, 25);
            lblPrompt.TabIndex = 0;
            lblPrompt.Text = "Enter Replacement Cost of Building:";
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.Silver;
            btnCalculate.Location = new Point(260, 278);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(112, 34);
            btnCalculate.TabIndex = 1;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtReplacement
            // 
            txtReplacement.Location = new Point(466, 100);
            txtReplacement.Name = "txtReplacement";
            txtReplacement.Size = new Size(150, 31);
            txtReplacement.TabIndex = 2;
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(171, 176);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(292, 44);
            lblResult.TabIndex = 3;
            // 
            // Backbutton
            // 
            Backbutton.BackColor = Color.Silver;
            Backbutton.Location = new Point(488, 278);
            Backbutton.Name = "Backbutton";
            Backbutton.Size = new Size(112, 34);
            Backbutton.TabIndex = 4;
            Backbutton.Text = "Back";
            Backbutton.UseVisualStyleBackColor = false;
            Backbutton.Click += Backbutton_Click;
            // 
            // MuchInsurance
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Backbutton);
            Controls.Add(lblResult);
            Controls.Add(txtReplacement);
            Controls.Add(btnCalculate);
            Controls.Add(lblPrompt);
            Name = "MuchInsurance";
            Text = "MuchInsurance";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPrompt;
        private Button btnCalculate;
        private TextBox txtReplacement;
        private Label lblResult;
        private Button Backbutton;
    }
}