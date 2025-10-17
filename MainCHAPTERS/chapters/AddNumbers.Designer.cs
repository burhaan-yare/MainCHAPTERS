namespace MainCHAPTERS
{
    partial class AddNumbers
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
            firstTextBox = new TextBox();
            secondTextBox = new TextBox();
            label1 = new Label();
            addButton = new Button();
            Backbutton = new Button();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // firstTextBox
            // 
            firstTextBox.Location = new Point(196, 99);
            firstTextBox.Name = "firstTextBox";
            firstTextBox.Size = new Size(150, 31);
            firstTextBox.TabIndex = 0;
            // 
            // secondTextBox
            // 
            secondTextBox.Location = new Point(196, 161);
            secondTextBox.Name = "secondTextBox";
            secondTextBox.Size = new Size(150, 31);
            secondTextBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(64, 19);
            label1.Name = "label1";
            label1.Size = new Size(431, 27);
            label1.TabIndex = 2;
            label1.Text = "Enter two numbers (integers only pleace)";
            // 
            // addButton
            // 
            addButton.BackColor = Color.Gray;
            addButton.Location = new Point(137, 298);
            addButton.Name = "addButton";
            addButton.Size = new Size(114, 46);
            addButton.TabIndex = 3;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // Backbutton
            // 
            Backbutton.BackColor = Color.Gray;
            Backbutton.Location = new Point(286, 298);
            Backbutton.Name = "Backbutton";
            Backbutton.Size = new Size(114, 46);
            Backbutton.TabIndex = 4;
            Backbutton.Text = "Back";
            Backbutton.UseVisualStyleBackColor = false;
            Backbutton.Click += Backbutton_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 128, 128);
            groupBox1.Controls.Add(Backbutton);
            groupBox1.Controls.Add(addButton);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(secondTextBox);
            groupBox1.Controls.Add(firstTextBox);
            groupBox1.Location = new Point(86, 16);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(566, 403);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "prepar burhan";
            // 
            // AddNumbers
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "AddNumbers";
            Text = "AddNumbers";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox firstTextBox;
        private TextBox secondTextBox;
        private Label label1;
        private Button addButton;
        private Button Backbutton;
        private GroupBox groupBox1;
    }
}