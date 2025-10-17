namespace MainCHAPTERS
{
    partial class RadioButton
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
            footballRadioButton = new System.Windows.Forms.RadioButton();
            basketballRadioButton = new System.Windows.Forms.RadioButton();
            baseballRadioButton = new System.Windows.Forms.RadioButton();
            okButton = new Button();
            SuspendLayout();
            // 
            // footballRadioButton
            // 
            footballRadioButton.AutoSize = true;
            footballRadioButton.Location = new Point(196, 84);
            footballRadioButton.Name = "footballRadioButton";
            footballRadioButton.Size = new Size(102, 29);
            footballRadioButton.TabIndex = 0;
            footballRadioButton.TabStop = true;
            footballRadioButton.Text = "Football";
            footballRadioButton.UseVisualStyleBackColor = true;
            // 
            // basketballRadioButton
            // 
            basketballRadioButton.AutoSize = true;
            basketballRadioButton.Location = new Point(196, 148);
            basketballRadioButton.Name = "basketballRadioButton";
            basketballRadioButton.Size = new Size(116, 29);
            basketballRadioButton.TabIndex = 1;
            basketballRadioButton.TabStop = true;
            basketballRadioButton.Text = "Basketball";
            basketballRadioButton.UseVisualStyleBackColor = true;
            // 
            // baseballRadioButton
            // 
            baseballRadioButton.AutoSize = true;
            baseballRadioButton.Location = new Point(196, 208);
            baseballRadioButton.Name = "baseballRadioButton";
            baseballRadioButton.Size = new Size(101, 29);
            baseballRadioButton.TabIndex = 2;
            baseballRadioButton.TabStop = true;
            baseballRadioButton.Text = "Baseball";
            baseballRadioButton.UseVisualStyleBackColor = true;
            // 
            // okButton
            // 
            okButton.Location = new Point(226, 307);
            okButton.Name = "okButton";
            okButton.Size = new Size(112, 34);
            okButton.TabIndex = 3;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // RadioButton
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(okButton);
            Controls.Add(baseballRadioButton);
            Controls.Add(basketballRadioButton);
            Controls.Add(footballRadioButton);
            Name = "RadioButton";
            Text = "RadioButton";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.RadioButton footballRadioButton;
        private System.Windows.Forms.RadioButton basketballRadioButton;
        private System.Windows.Forms.RadioButton baseballRadioButton;
        private Button okButton;
    }
}