namespace MainCHAPTERS
{
    partial class Property_Tax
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
            lblPropertyValue = new Label();
            txtPropertyValue = new TextBox();
            lblTaxOutput = new Label();
            btnCalculate = new Button();
            SuspendLayout();
            // 
            // lblPropertyValue
            // 
            lblPropertyValue.AutoSize = true;
            lblPropertyValue.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPropertyValue.Location = new Point(95, 81);
            lblPropertyValue.Name = "lblPropertyValue";
            lblPropertyValue.Size = new Size(210, 23);
            lblPropertyValue.TabIndex = 0;
            lblPropertyValue.Text = "Enter property value:";
            // 
            // txtPropertyValue
            // 
            txtPropertyValue.AcceptsReturn = true;
            txtPropertyValue.Location = new Point(358, 81);
            txtPropertyValue.Name = "txtPropertyValue";
            txtPropertyValue.Size = new Size(150, 31);
            txtPropertyValue.TabIndex = 1;
            // 
            // lblTaxOutput
            // 
            lblTaxOutput.BorderStyle = BorderStyle.FixedSingle;
            lblTaxOutput.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTaxOutput.Location = new Point(241, 172);
            lblTaxOutput.Name = "lblTaxOutput";
            lblTaxOutput.Size = new Size(236, 29);
            lblTaxOutput.TabIndex = 3;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(265, 245);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(112, 34);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // Property_Tax
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCalculate);
            Controls.Add(lblTaxOutput);
            Controls.Add(txtPropertyValue);
            Controls.Add(lblPropertyValue);
            Name = "Property_Tax";
            Text = "Property_Tax";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPropertyValue;
        private TextBox txtPropertyValue;
        private Label lblTaxOutput;
        private Button btnCalculate;
    }
}