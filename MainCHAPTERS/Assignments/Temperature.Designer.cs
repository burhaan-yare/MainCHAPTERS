namespace MainCHAPTERS
{
    partial class Temperature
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
            txtTemperature = new TextBox();
            btnToFahrenheit = new Button();
            btnToCelsius = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // txtTemperature
            // 
            txtTemperature.Location = new Point(253, 33);
            txtTemperature.Name = "txtTemperature";
            txtTemperature.Size = new Size(249, 31);
            txtTemperature.TabIndex = 0;
            // 
            // btnToFahrenheit
            // 
            btnToFahrenheit.BackColor = Color.Silver;
            btnToFahrenheit.Location = new Point(213, 284);
            btnToFahrenheit.Name = "btnToFahrenheit";
            btnToFahrenheit.Size = new Size(96, 65);
            btnToFahrenheit.TabIndex = 1;
            btnToFahrenheit.Text = "Convert input";
            btnToFahrenheit.UseVisualStyleBackColor = false;
            btnToFahrenheit.Click += btnToFahrenheit_Click;
            // 
            // btnToCelsius
            // 
            btnToCelsius.BackColor = Color.Silver;
            btnToCelsius.Location = new Point(415, 284);
            btnToCelsius.Name = "btnToCelsius";
            btnToCelsius.Size = new Size(96, 65);
            btnToCelsius.TabIndex = 2;
            btnToCelsius.Text = "Convert input";
            btnToCelsius.UseVisualStyleBackColor = false;
            btnToCelsius.Click += btnToCelsius_Click;
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(266, 163);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(209, 43);
            lblResult.TabIndex = 3;
            // 
            // Temperature
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnToCelsius);
            Controls.Add(btnToFahrenheit);
            Controls.Add(txtTemperature);
            Name = "Temperature";
            Text = "Temperature";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTemperature;
        private Button btnToFahrenheit;
        private Button btnToCelsius;
        private Label lblResult;
    }
}