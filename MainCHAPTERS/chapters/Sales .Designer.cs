namespace MainCHAPTERS
{
    partial class Sales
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
            txtPurchase = new TextBox();
            label1 = new Label();
            btnCalculate = new Button();
            lblPurchase = new Label();
            lblStateTax = new Label();
            lblCountyTax = new Label();
            lblTotalTax = new Label();
            lblTotalSale = new Label();
            SuspendLayout();
            // 
            // txtPurchase
            // 
            txtPurchase.Location = new Point(109, 37);
            txtPurchase.Name = "txtPurchase";
            txtPurchase.Size = new Size(265, 31);
            txtPurchase.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(180, 142);
            label1.Name = "label1";
            label1.Size = new Size(0, 25);
            label1.TabIndex = 1;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(626, 169);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(102, 63);
            btnCalculate.TabIndex = 2;
            btnCalculate.Text = "Calculate Total";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblPurchase
            // 
            lblPurchase.BorderStyle = BorderStyle.FixedSingle;
            lblPurchase.Location = new Point(109, 134);
            lblPurchase.Name = "lblPurchase";
            lblPurchase.Size = new Size(210, 33);
            lblPurchase.TabIndex = 3;
            // 
            // lblStateTax
            // 
            lblStateTax.BorderStyle = BorderStyle.FixedSingle;
            lblStateTax.Location = new Point(109, 187);
            lblStateTax.Name = "lblStateTax";
            lblStateTax.Size = new Size(210, 33);
            lblStateTax.TabIndex = 4;
            // 
            // lblCountyTax
            // 
            lblCountyTax.BorderStyle = BorderStyle.FixedSingle;
            lblCountyTax.Location = new Point(109, 242);
            lblCountyTax.Name = "lblCountyTax";
            lblCountyTax.Size = new Size(210, 33);
            lblCountyTax.TabIndex = 5;
            // 
            // lblTotalTax
            // 
            lblTotalTax.BorderStyle = BorderStyle.FixedSingle;
            lblTotalTax.Location = new Point(109, 305);
            lblTotalTax.Name = "lblTotalTax";
            lblTotalTax.Size = new Size(210, 33);
            lblTotalTax.TabIndex = 6;
            // 
            // lblTotalSale
            // 
            lblTotalSale.BorderStyle = BorderStyle.FixedSingle;
            lblTotalSale.Location = new Point(109, 368);
            lblTotalSale.Name = "lblTotalSale";
            lblTotalSale.Size = new Size(210, 33);
            lblTotalSale.TabIndex = 7;
            // 
            // Sales
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTotalSale);
            Controls.Add(lblTotalTax);
            Controls.Add(lblCountyTax);
            Controls.Add(lblStateTax);
            Controls.Add(lblPurchase);
            Controls.Add(btnCalculate);
            Controls.Add(label1);
            Controls.Add(txtPurchase);
            Name = "Sales";
            Text = "Sales";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPurchase;
        private Label label1;
        private Button btnCalculate;
        private Label lblPurchase;
        private Label lblStateTax;
        private Label lblCountyTax;
        private Label lblTotalTax;
        private Label lblTotalSale;
    }
}