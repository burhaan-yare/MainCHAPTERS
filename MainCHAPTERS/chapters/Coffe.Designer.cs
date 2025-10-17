namespace MainCHAPTERS
{
    partial class Coffe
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
            radioButtonCoffee = new System.Windows.Forms.RadioButton();
            radioButtonTea = new System.Windows.Forms.RadioButton();
            radioButtonSoftDrink = new System.Windows.Forms.RadioButton();
            okButton = new Button();
            SuspendLayout();
            // 
            // radioButtonCoffee
            // 
            radioButtonCoffee.AutoSize = true;
            radioButtonCoffee.BackColor = Color.Gray;
            radioButtonCoffee.Location = new Point(185, 80);
            radioButtonCoffee.Name = "radioButtonCoffee";
            radioButtonCoffee.Size = new Size(80, 29);
            radioButtonCoffee.TabIndex = 0;
            radioButtonCoffee.TabStop = true;
            radioButtonCoffee.Text = "Coffe";
            radioButtonCoffee.UseVisualStyleBackColor = false;
            // 
            // radioButtonTea
            // 
            radioButtonTea.AutoSize = true;
            radioButtonTea.BackColor = Color.Gray;
            radioButtonTea.Location = new Point(185, 137);
            radioButtonTea.Name = "radioButtonTea";
            radioButtonTea.Size = new Size(62, 29);
            radioButtonTea.TabIndex = 1;
            radioButtonTea.TabStop = true;
            radioButtonTea.Text = "Tea";
            radioButtonTea.UseVisualStyleBackColor = false;
            // 
            // radioButtonSoftDrink
            // 
            radioButtonSoftDrink.AutoSize = true;
            radioButtonSoftDrink.BackColor = Color.Gray;
            radioButtonSoftDrink.Location = new Point(185, 194);
            radioButtonSoftDrink.Name = "radioButtonSoftDrink";
            radioButtonSoftDrink.Size = new Size(117, 29);
            radioButtonSoftDrink.TabIndex = 2;
            radioButtonSoftDrink.TabStop = true;
            radioButtonSoftDrink.Text = "Soft Drink";
            radioButtonSoftDrink.UseVisualStyleBackColor = false;
            radioButtonSoftDrink.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // okButton
            // 
            okButton.Location = new Point(285, 283);
            okButton.Name = "okButton";
            okButton.Size = new Size(112, 34);
            okButton.TabIndex = 3;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // Coffe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 64, 0);
            ClientSize = new Size(516, 382);
            Controls.Add(okButton);
            Controls.Add(radioButtonSoftDrink);
            Controls.Add(radioButtonTea);
            Controls.Add(radioButtonCoffee);
            Name = "Coffe";
            Text = "Coffe";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.RadioButton radioButtonCoffee;
        private System.Windows.Forms.RadioButton radioButtonTea;
        private System.Windows.Forms.RadioButton radioButtonSoftDrink;
        private Button okButton;
    }
}