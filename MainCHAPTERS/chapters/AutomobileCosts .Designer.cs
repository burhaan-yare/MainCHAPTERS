namespace MainCHAPTERS
{
    partial class AutomobileCosts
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
            lblLoan = new Label();
            lblInsurance = new Label();
            txtLoan = new TextBox();
            txtInsurance = new TextBox();
            lblGas = new Label();
            txtGas = new TextBox();
            lblTires = new Label();
            txtTires = new TextBox();
            lblMaintenance = new Label();
            txtMaintenance = new TextBox();
            lblMonthlyTotal = new Label();
            btnCalculate = new Button();
            lblAnnualTotal = new Label();
            label1 = new Label();
            Backbutton = new Button();
            SuspendLayout();
            // 
            // lblLoan
            // 
            lblLoan.AutoSize = true;
            lblLoan.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLoan.Location = new Point(62, 52);
            lblLoan.Name = "lblLoan";
            lblLoan.Size = new Size(151, 23);
            lblLoan.TabIndex = 0;
            lblLoan.Text = "Loan Payment:";
            // 
            // lblInsurance
            // 
            lblInsurance.AutoSize = true;
            lblInsurance.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInsurance.Location = new Point(62, 88);
            lblInsurance.Name = "lblInsurance";
            lblInsurance.Size = new Size(108, 23);
            lblInsurance.TabIndex = 1;
            lblInsurance.Text = "Insurance:";
            // 
            // txtLoan
            // 
            txtLoan.Location = new Point(352, 52);
            txtLoan.Name = "txtLoan";
            txtLoan.Size = new Size(150, 31);
            txtLoan.TabIndex = 2;
            // 
            // txtInsurance
            // 
            txtInsurance.Location = new Point(352, 97);
            txtInsurance.Name = "txtInsurance";
            txtInsurance.Size = new Size(150, 31);
            txtInsurance.TabIndex = 3;
            // 
            // lblGas
            // 
            lblGas.AutoSize = true;
            lblGas.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGas.Location = new Point(72, 129);
            lblGas.Name = "lblGas";
            lblGas.Size = new Size(52, 23);
            lblGas.TabIndex = 4;
            lblGas.Text = "Gas:";
            // 
            // txtGas
            // 
            txtGas.Location = new Point(352, 143);
            txtGas.Name = "txtGas";
            txtGas.Size = new Size(150, 31);
            txtGas.TabIndex = 5;
            // 
            // lblTires
            // 
            lblTires.AutoSize = true;
            lblTires.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTires.Location = new Point(72, 206);
            lblTires.Name = "lblTires";
            lblTires.Size = new Size(44, 23);
            lblTires.TabIndex = 8;
            lblTires.Text = "Oil:";
            // 
            // txtTires
            // 
            txtTires.Location = new Point(352, 185);
            txtTires.Name = "txtTires";
            txtTires.Size = new Size(150, 31);
            txtTires.TabIndex = 9;
            // 
            // lblMaintenance
            // 
            lblMaintenance.AutoSize = true;
            lblMaintenance.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMaintenance.Location = new Point(72, 246);
            lblMaintenance.Name = "lblMaintenance";
            lblMaintenance.Size = new Size(136, 23);
            lblMaintenance.TabIndex = 10;
            lblMaintenance.Text = "Maintenance:";
            // 
            // txtMaintenance
            // 
            txtMaintenance.Location = new Point(352, 226);
            txtMaintenance.Name = "txtMaintenance";
            txtMaintenance.Size = new Size(150, 31);
            txtMaintenance.TabIndex = 11;
            // 
            // lblMonthlyTotal
            // 
            lblMonthlyTotal.BackColor = Color.FromArgb(255, 192, 128);
            lblMonthlyTotal.BorderStyle = BorderStyle.FixedSingle;
            lblMonthlyTotal.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMonthlyTotal.Location = new Point(132, 360);
            lblMonthlyTotal.Name = "lblMonthlyTotal";
            lblMonthlyTotal.Size = new Size(477, 30);
            lblMonthlyTotal.TabIndex = 12;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.Silver;
            btnCalculate.Location = new Point(311, 502);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(110, 43);
            btnCalculate.TabIndex = 13;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblAnnualTotal
            // 
            lblAnnualTotal.BackColor = Color.FromArgb(255, 192, 128);
            lblAnnualTotal.BorderStyle = BorderStyle.FixedSingle;
            lblAnnualTotal.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAnnualTotal.Location = new Point(132, 416);
            lblAnnualTotal.Name = "lblAnnualTotal";
            lblAnnualTotal.Size = new Size(477, 28);
            lblAnnualTotal.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(72, 170);
            label1.Name = "label1";
            label1.Size = new Size(52, 23);
            label1.TabIndex = 15;
            label1.Text = "Gas:";
            // 
            // Backbutton
            // 
            Backbutton.BackColor = Color.Silver;
            Backbutton.Location = new Point(543, 502);
            Backbutton.Name = "Backbutton";
            Backbutton.Size = new Size(110, 43);
            Backbutton.TabIndex = 16;
            Backbutton.Text = "Back ";
            Backbutton.UseVisualStyleBackColor = false;
            Backbutton.Click += Backbutton_Click;
            // 
            // AutomobileCosts
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(1138, 642);
            Controls.Add(Backbutton);
            Controls.Add(label1);
            Controls.Add(lblAnnualTotal);
            Controls.Add(btnCalculate);
            Controls.Add(lblMonthlyTotal);
            Controls.Add(txtMaintenance);
            Controls.Add(lblMaintenance);
            Controls.Add(txtTires);
            Controls.Add(lblTires);
            Controls.Add(txtGas);
            Controls.Add(lblGas);
            Controls.Add(txtInsurance);
            Controls.Add(txtLoan);
            Controls.Add(lblInsurance);
            Controls.Add(lblLoan);
            Name = "AutomobileCosts";
            Text = "AutomobileCosts";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLoan;
        private Label lblInsurance;
        private TextBox txtLoan;
        private TextBox txtInsurance;
        private Label lblGas;
        private TextBox txtGas;
        private Label txtOil;
        private Label lblTires;
        private TextBox txtTires;
        private Label lblMaintenance;
        private TextBox txtMaintenance;
        private Label lblMonthlyTotal;
        private Button btnCalculate;
        private Label lblAnnualTotal;
        private Label label1;
        private Button Backbutton;
    }
}