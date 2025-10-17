namespace MainCHAPTERS
{
    partial class CheckBox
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
            pepperoniCheckBox = new System.Windows.Forms.CheckBox();
            anchoviesCheckBox = new System.Windows.Forms.CheckBox();
            okButton = new Button();
            label1 = new Label();
            cheeseCheckBox = new System.Windows.Forms.CheckBox();
            SuspendLayout();
            // 
            // pepperoniCheckBox
            // 
            pepperoniCheckBox.AutoSize = true;
            pepperoniCheckBox.Location = new Point(169, 121);
            pepperoniCheckBox.Name = "pepperoniCheckBox";
            pepperoniCheckBox.Size = new Size(123, 29);
            pepperoniCheckBox.TabIndex = 0;
            pepperoniCheckBox.Text = " Pepperoni";
            pepperoniCheckBox.UseVisualStyleBackColor = true;
            // 
            // anchoviesCheckBox
            // 
            anchoviesCheckBox.AutoSize = true;
            anchoviesCheckBox.Location = new Point(169, 237);
            anchoviesCheckBox.Name = "anchoviesCheckBox";
            anchoviesCheckBox.Size = new Size(124, 29);
            anchoviesCheckBox.TabIndex = 2;
            anchoviesCheckBox.Text = " Anchovies";
            anchoviesCheckBox.UseVisualStyleBackColor = true;
            // 
            // okButton
            // 
            okButton.Location = new Point(325, 324);
            okButton.Name = "okButton";
            okButton.Size = new Size(112, 34);
            okButton.TabIndex = 3;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(83, 42);
            label1.Name = "label1";
            label1.Size = new Size(291, 27);
            label1.TabIndex = 4;
            label1.Text = "Select Your Pizza Toppigns";
            // 
            // cheeseCheckBox
            // 
            cheeseCheckBox.AutoSize = true;
            cheeseCheckBox.Location = new Point(169, 179);
            cheeseCheckBox.Name = "cheeseCheckBox";
            cheeseCheckBox.Size = new Size(91, 29);
            cheeseCheckBox.TabIndex = 5;
            cheeseCheckBox.Text = "cheese";
            cheeseCheckBox.UseVisualStyleBackColor = true;
            // 
            // CheckBox
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(607, 450);
            Controls.Add(cheeseCheckBox);
            Controls.Add(label1);
            Controls.Add(okButton);
            Controls.Add(anchoviesCheckBox);
            Controls.Add(pepperoniCheckBox);
            Name = "CheckBox";
            Text = "CheckBox";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.CheckBox pepperoniCheckBox;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox anchoviesCheckBox;
        private Button okButton;
        private Label label1;
        private System.Windows.Forms.CheckBox cheeseCheckBox;
    }
}