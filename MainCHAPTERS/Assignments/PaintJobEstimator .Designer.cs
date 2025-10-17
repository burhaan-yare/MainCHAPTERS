namespace MainCHAPTERS
{
    partial class PaintJobEstimator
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
            lblSqFt = new Label();
            lblLaborHours = new Label();
            lblGallons = new Label();
            lblPaintPrice = new Label();
            txtSqFt = new TextBox();
            txtPaintPrice = new TextBox();
            btnCalculate = new Button();
            SuspendLayout();
            // 
            // lblSqFt
            // 
            lblSqFt.AutoSize = true;
            lblSqFt.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSqFt.Location = new Point(54, 52);
            lblSqFt.Name = "lblSqFt";
            lblSqFt.Size = new Size(201, 23);
            lblSqFt.TabIndex = 0;
            lblSqFt.Text = "Square feet to paint:";
            // 
            // lblLaborHours
            // 
            lblLaborHours.BorderStyle = BorderStyle.FixedSingle;
            lblLaborHours.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLaborHours.Location = new Point(252, 239);
            lblLaborHours.Name = "lblLaborHours";
            lblLaborHours.Size = new Size(289, 38);
            lblLaborHours.TabIndex = 2;
            // 
            // lblGallons
            // 
            lblGallons.BorderStyle = BorderStyle.FixedSingle;
            lblGallons.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGallons.Location = new Point(252, 184);
            lblGallons.Name = "lblGallons";
            lblGallons.Size = new Size(289, 35);
            lblGallons.TabIndex = 3;
            // 
            // lblPaintPrice
            // 
            lblPaintPrice.AutoSize = true;
            lblPaintPrice.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPaintPrice.Location = new Point(42, 115);
            lblPaintPrice.Name = "lblPaintPrice";
            lblPaintPrice.Size = new Size(238, 23);
            lblPaintPrice.TabIndex = 4;
            lblPaintPrice.Text = "Price per gallon of paint:";
            // 
            // txtSqFt
            // 
            txtSqFt.Location = new Point(334, 48);
            txtSqFt.Name = "txtSqFt";
            txtSqFt.Size = new Size(150, 31);
            txtSqFt.TabIndex = 5;
            // 
            // txtPaintPrice
            // 
            txtPaintPrice.Location = new Point(334, 111);
            txtPaintPrice.Name = "txtPaintPrice";
            txtPaintPrice.Size = new Size(150, 31);
            txtPaintPrice.TabIndex = 8;
            // 
            // btnCalculate
            // 
            btnCalculate.AccessibleRole = AccessibleRole.Clock;
            btnCalculate.Location = new Point(350, 328);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(112, 34);
            btnCalculate.TabIndex = 9;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // PaintJobEstimator
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCalculate);
            Controls.Add(txtPaintPrice);
            Controls.Add(txtSqFt);
            Controls.Add(lblPaintPrice);
            Controls.Add(lblGallons);
            Controls.Add(lblLaborHours);
            Controls.Add(lblSqFt);
            Name = "PaintJobEstimator";
            Text = "PaintJobEstimator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSqFt;
        private Label lblLaborHours;
        private Label lblGallons;
        private Label lblPaintPrice;
        private TextBox txtSqFt;
        private TextBox txtPaintPrice;
        private Button btnCalculate;
    }
}