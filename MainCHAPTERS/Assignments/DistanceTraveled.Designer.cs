namespace MainCHAPTERS
{
    partial class DistanceTraveled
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
            txtSpeed = new TextBox();
            btn5Hours = new Button();
            btn8Hours = new Button();
            btn12Hours = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(80, 88);
            label1.Name = "label1";
            label1.Size = new Size(124, 23);
            label1.TabIndex = 0;
            label1.Text = "Enter Speed";
            // 
            // txtSpeed
            // 
            txtSpeed.Location = new Point(340, 78);
            txtSpeed.Name = "txtSpeed";
            txtSpeed.Size = new Size(150, 31);
            txtSpeed.TabIndex = 1;
            // 
            // btn5Hours
            // 
            btn5Hours.Location = new Point(53, 291);
            btn5Hours.Name = "btn5Hours";
            btn5Hours.Size = new Size(118, 66);
            btn5Hours.TabIndex = 2;
            btn5Hours.Text = "Distance Five Hours";
            btn5Hours.UseVisualStyleBackColor = true;
            btn5Hours.Click += btn5Hours_Click;
            // 
            // btn8Hours
            // 
            btn8Hours.Location = new Point(282, 303);
            btn8Hours.Name = "btn8Hours";
            btn8Hours.Size = new Size(118, 66);
            btn8Hours.TabIndex = 3;
            btn8Hours.Text = "Distance 8 Hours";
            btn8Hours.UseVisualStyleBackColor = true;
            btn8Hours.Click += btn8Hours_Click;
            // 
            // btn12Hours
            // 
            btn12Hours.Location = new Point(540, 291);
            btn12Hours.Name = "btn12Hours";
            btn12Hours.Size = new Size(118, 66);
            btn12Hours.TabIndex = 4;
            btn12Hours.Text = "Distance 12 Hours";
            btn12Hours.UseVisualStyleBackColor = true;
            btn12Hours.Click += btn12Hours_Click;
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(233, 185);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(350, 54);
            lblResult.TabIndex = 5;
            lblResult.Click += lblResult_Click;
            // 
            // DistanceTraveled
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btn12Hours);
            Controls.Add(btn8Hours);
            Controls.Add(btn5Hours);
            Controls.Add(txtSpeed);
            Controls.Add(label1);
            Name = "DistanceTraveled";
            Text = "DistanceTraveled";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSpeed;
        private Button btn5Hours;
        private Button btn8Hours;
        private Button btn12Hours;
        private Label lblResult;
    }
}