namespace MainCHAPTERS
{
    partial class FoodChange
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
            lblFoodCharge = new Label();
            label = new Label();
            txtFoodCharge = new TextBox();
            btnCalculate = new Button();
            lblTax = new Label();
            lblTotal = new Label();
            lblTix = new Label();
            labelTotal = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblFoodCharge
            // 
            lblFoodCharge.AutoSize = true;
            lblFoodCharge.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFoodCharge.Location = new Point(128, 97);
            lblFoodCharge.Name = "lblFoodCharge";
            lblFoodCharge.Size = new Size(192, 23);
            lblFoodCharge.TabIndex = 0;
            lblFoodCharge.Text = "Enter Food Charge:";
            // 
            // label
            // 
            label.BorderStyle = BorderStyle.FixedSingle;
            label.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label.Location = new Point(398, 221);
            label.Name = "label";
            label.Size = new Size(194, 33);
            label.TabIndex = 1;
            label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtFoodCharge
            // 
            txtFoodCharge.Location = new Point(398, 93);
            txtFoodCharge.Name = "txtFoodCharge";
            txtFoodCharge.Size = new Size(224, 31);
            txtFoodCharge.TabIndex = 2;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.Silver;
            btnCalculate.Location = new Point(398, 406);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(192, 90);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblTax
            // 
            lblTax.BorderStyle = BorderStyle.FixedSingle;
            lblTax.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTax.Location = new Point(398, 158);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(194, 35);
            lblTax.TabIndex = 4;
            lblTax.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(194, 293);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(53, 25);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "Total:";
            // 
            // lblTix
            // 
            lblTix.AutoSize = true;
            lblTix.Location = new Point(194, 221);
            lblTix.Name = "lblTix";
            lblTix.Size = new Size(40, 25);
            lblTix.TabIndex = 6;
            lblTix.Text = "Tip:";
            lblTix.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelTotal
            // 
            labelTotal.BorderStyle = BorderStyle.FixedSingle;
            labelTotal.Location = new Point(398, 293);
            labelTotal.Name = "labelTotal";
            labelTotal.Size = new Size(194, 38);
            labelTotal.TabIndex = 7;
            labelTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(194, 158);
            label1.Name = "label1";
            label1.Size = new Size(81, 25);
            label1.TabIndex = 8;
            label1.Text = "Amount:";
            // 
            // FoodChange
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(1098, 663);
            Controls.Add(label1);
            Controls.Add(labelTotal);
            Controls.Add(lblTix);
            Controls.Add(lblTotal);
            Controls.Add(lblTax);
            Controls.Add(btnCalculate);
            Controls.Add(txtFoodCharge);
            Controls.Add(label);
            Controls.Add(lblFoodCharge);
            Name = "FoodChange";
            Text = "FoodChange";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFoodCharge;
        private Label label;
        private TextBox txtFoodCharge;
        private Button btnCalculate;
        private Label lblTax;
        private Label lblTotal;
        private Label lblTix;
        private Label labelTotal;
        private Label label1;
    }
}