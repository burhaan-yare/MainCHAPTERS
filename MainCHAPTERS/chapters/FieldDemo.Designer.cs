namespace MainCHAPTERS
{
    partial class FieldDemo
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
            showNameButton = new Button();
            carmenButton = new Button();
            chrisButton = new Button();
            SuspendLayout();
            // 
            // showNameButton
            // 
            showNameButton.BackColor = Color.Silver;
            showNameButton.Location = new Point(274, 105);
            showNameButton.Name = "showNameButton";
            showNameButton.Size = new Size(130, 67);
            showNameButton.TabIndex = 0;
            showNameButton.Text = "Show Name";
            showNameButton.UseVisualStyleBackColor = false;
            showNameButton.Click += showNameButton_Click;
            // 
            // carmenButton
            // 
            carmenButton.BackColor = Color.Silver;
            carmenButton.Location = new Point(395, 233);
            carmenButton.Name = "carmenButton";
            carmenButton.Size = new Size(147, 81);
            carmenButton.TabIndex = 1;
            carmenButton.Text = "Change Name to carmen";
            carmenButton.UseVisualStyleBackColor = false;
            carmenButton.Click += carmenButton_Click;
            // 
            // chrisButton
            // 
            chrisButton.BackColor = Color.Silver;
            chrisButton.Location = new Point(132, 233);
            chrisButton.Name = "chrisButton";
            chrisButton.Size = new Size(144, 81);
            chrisButton.TabIndex = 2;
            chrisButton.Text = "Change Name to chris";
            chrisButton.UseVisualStyleBackColor = false;
            chrisButton.Click += chrisButton_Click;
            // 
            // FieldDemo
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(chrisButton);
            Controls.Add(carmenButton);
            Controls.Add(showNameButton);
            Name = "FieldDemo";
            Text = "FieldDemo";
            ResumeLayout(false);
        }

        #endregion

        private Button showNameButton;
        private Button carmenButton;
        private Button chrisButton;
    }
}