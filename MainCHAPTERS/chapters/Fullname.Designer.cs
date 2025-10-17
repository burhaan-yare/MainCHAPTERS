namespace MainCHAPTERS
{
    partial class Fullname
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
            label2 = new Label();
            label3 = new Label();
            firstNameTextBox = new TextBox();
            lastNameTextBox = new TextBox();
            fullNameLabel = new Label();
            showNameButton = new Button();
            exitButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(104, 71);
            label1.Name = "label1";
            label1.Size = new Size(219, 23);
            label1.TabIndex = 0;
            label1.Text = "Enter your first name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(104, 162);
            label2.Name = "label2";
            label2.Size = new Size(214, 23);
            label2.TabIndex = 1;
            label2.Text = "this is your full name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(104, 114);
            label3.Name = "label3";
            label3.Size = new Size(214, 23);
            label3.TabIndex = 2;
            label3.Text = "Enter your last name:";
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Location = new Point(400, 67);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(150, 31);
            firstNameTextBox.TabIndex = 3;
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Location = new Point(400, 114);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(150, 31);
            lastNameTextBox.TabIndex = 4;
            // 
            // fullNameLabel
            // 
            fullNameLabel.BorderStyle = BorderStyle.FixedSingle;
            fullNameLabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            fullNameLabel.Location = new Point(400, 162);
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.Size = new Size(150, 29);
            fullNameLabel.TabIndex = 5;
            // 
            // showNameButton
            // 
            showNameButton.BackColor = Color.Silver;
            showNameButton.Location = new Point(114, 267);
            showNameButton.Name = "showNameButton";
            showNameButton.Size = new Size(119, 43);
            showNameButton.TabIndex = 6;
            showNameButton.Text = "Show Name";
            showNameButton.UseVisualStyleBackColor = false;
            showNameButton.Click += showNameButton_Click;
            // 
            // exitButton
            // 
            exitButton.BackColor = Color.Silver;
            exitButton.Location = new Point(311, 267);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(119, 43);
            exitButton.TabIndex = 7;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = false;
            exitButton.Click += exitButton_Click;
            // 
            // Fullname
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(800, 450);
            Controls.Add(exitButton);
            Controls.Add(showNameButton);
            Controls.Add(fullNameLabel);
            Controls.Add(lastNameTextBox);
            Controls.Add(firstNameTextBox);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Fullname";
            Text = "Fullname";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox firstNameTextBox;
        private TextBox lastNameTextBox;
        private Label fullNameLabel;
        private Button showNameButton;
        private Button exitButton;
    }
}