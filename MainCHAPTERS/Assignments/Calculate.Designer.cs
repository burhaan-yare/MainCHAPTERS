namespace MainCHAPTERS
{
    partial class Calculate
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
            txtNumber1 = new TextBox();
            txtNumber2 = new TextBox();
            btnAdd = new Button();
            btnMultiply = new Button();
            btnDivide = new Button();
            lblResult = new Label();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtNumber1
            // 
            txtNumber1.Location = new Point(319, 61);
            txtNumber1.Name = "txtNumber1";
            txtNumber1.Size = new Size(150, 31);
            txtNumber1.TabIndex = 0;
            // 
            // txtNumber2
            // 
            txtNumber2.Location = new Point(319, 115);
            txtNumber2.Name = "txtNumber2";
            txtNumber2.Size = new Size(150, 31);
            txtNumber2.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Gray;
            btnAdd.Location = new Point(178, 330);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 72);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add Button";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.BackColor = Color.Gray;
            btnMultiply.Location = new Point(344, 330);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(106, 72);
            btnMultiply.TabIndex = 4;
            btnMultiply.Text = "Multiply Button";
            btnMultiply.UseVisualStyleBackColor = false;
            btnMultiply.Click += btnMultiply_Click;
            // 
            // btnDivide
            // 
            btnDivide.BackColor = Color.Gray;
            btnDivide.Location = new Point(537, 330);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(102, 72);
            btnDivide.TabIndex = 5;
            btnDivide.Text = "Divide Button";
            btnDivide.UseVisualStyleBackColor = false;
            btnDivide.Click += btnDivide_Click;
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.ForeColor = Color.Cyan;
            lblResult.Location = new Point(230, 241);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(315, 35);
            lblResult.TabIndex = 6;
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 65);
            label1.Name = "label1";
            label1.Size = new Size(221, 23);
            label1.TabIndex = 7;
            label1.Text = "Enter the number one:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(27, 123);
            label2.Name = "label2";
            label2.Size = new Size(223, 23);
            label2.TabIndex = 8;
            label2.Text = "Enter the number two:\r\n";
            // 
            // Calculate
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblResult);
            Controls.Add(btnDivide);
            Controls.Add(btnMultiply);
            Controls.Add(btnAdd);
            Controls.Add(txtNumber2);
            Controls.Add(txtNumber1);
            Name = "Calculate";
            Text = "Calculate";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumber1;
        private TextBox txtNumber2;
        private Button btnAdd;
        private Button btnMultiply;
        private Button btnDivide;
        private Label lblResult;
        private Label label1;
        private Label label2;
    }
}