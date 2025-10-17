namespace MainCHAPTERS
{
    partial class BodyMassIndex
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
            lblWeight = new Label();
            txtWeight = new TextBox();
            lblHeight = new Label();
            txtHeight = new TextBox();
            btnCalculate = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // lblWeight
            // 
            lblWeight.AutoSize = true;
            lblWeight.Font = new Font("Century", 10F);
            lblWeight.Location = new Point(114, 88);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(136, 23);
            lblWeight.TabIndex = 0;
            lblWeight.Text = "Enter Weight";
            // 
            // txtWeight
            // 
            txtWeight.BackColor = SystemColors.InactiveCaption;
            txtWeight.Location = new Point(361, 82);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(150, 31);
            txtWeight.TabIndex = 1;
            // 
            // lblHeight
            // 
            lblHeight.AutoSize = true;
            lblHeight.Font = new Font("Century", 10F);
            lblHeight.Location = new Point(114, 148);
            lblHeight.Name = "lblHeight";
            lblHeight.Size = new Size(133, 23);
            lblHeight.TabIndex = 2;
            lblHeight.Text = "Enter Height";
            // 
            // txtHeight
            // 
            txtHeight.BackColor = SystemColors.InactiveCaption;
            txtHeight.Location = new Point(361, 148);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(150, 31);
            txtHeight.TabIndex = 3;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.Silver;
            btnCalculate.Location = new Point(263, 311);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(115, 64);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Calculate BMI";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.FromArgb(192, 255, 192);
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.ForeColor = SystemColors.ActiveCaptionText;
            lblResult.Location = new Point(194, 219);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(236, 35);
            lblResult.TabIndex = 5;
            // 
            // BodyMassIndex
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(txtHeight);
            Controls.Add(lblHeight);
            Controls.Add(txtWeight);
            Controls.Add(lblWeight);
            Name = "BodyMassIndex";
            Text = "BodyMassIndex";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWeight;
        private TextBox txtWeight;
        private Label lblHeight;
        private TextBox txtHeight;
        private Button btnCalculate;
        private Label lblResult;
    }
}