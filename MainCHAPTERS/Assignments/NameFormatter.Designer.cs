namespace MainCHAPTERS
{
    partial class NameFormatter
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
            Titlenamelabel = new Label();
            lastNamelabel = new Label();
            middaleNamelabel = new Label();
            FirstNamelabel = new Label();
            lblResult = new Label();
            btnFormat1 = new Button();
            btnFormat2 = new Button();
            btnFormat3 = new Button();
            btnFormat4 = new Button();
            btnFormat5 = new Button();
            txtTitle = new TextBox();
            txtLastName = new TextBox();
            txtMiddleName = new TextBox();
            txtFirstName = new TextBox();
            SuspendLayout();
            // 
            // Titlenamelabel
            // 
            Titlenamelabel.AutoSize = true;
            Titlenamelabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Titlenamelabel.Location = new Point(133, 56);
            Titlenamelabel.Name = "Titlenamelabel";
            Titlenamelabel.Size = new Size(53, 23);
            Titlenamelabel.TabIndex = 0;
            Titlenamelabel.Text = "Title";
            // 
            // lastNamelabel
            // 
            lastNamelabel.AutoSize = true;
            lastNamelabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lastNamelabel.Location = new Point(133, 187);
            lastNamelabel.Name = "lastNamelabel";
            lastNamelabel.Size = new Size(118, 23);
            lastNamelabel.TabIndex = 1;
            lastNamelabel.Text = "Last Name:";
            // 
            // middaleNamelabel
            // 
            middaleNamelabel.AutoSize = true;
            middaleNamelabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            middaleNamelabel.Location = new Point(129, 148);
            middaleNamelabel.Name = "middaleNamelabel";
            middaleNamelabel.Size = new Size(134, 23);
            middaleNamelabel.TabIndex = 2;
            middaleNamelabel.Text = "Middle Nane:";
            // 
            // FirstNamelabel
            // 
            FirstNamelabel.AutoSize = true;
            FirstNamelabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FirstNamelabel.Location = new Point(129, 107);
            FirstNamelabel.Name = "FirstNamelabel";
            FirstNamelabel.Size = new Size(122, 23);
            FirstNamelabel.TabIndex = 3;
            FirstNamelabel.Text = "First Name:";
            FirstNamelabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(105, 264);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(442, 37);
            lblResult.TabIndex = 4;
            // 
            // btnFormat1
            // 
            btnFormat1.Location = new Point(32, 332);
            btnFormat1.Name = "btnFormat1";
            btnFormat1.Size = new Size(112, 34);
            btnFormat1.TabIndex = 5;
            btnFormat1.Text = "Format1";
            btnFormat1.UseVisualStyleBackColor = true;
            btnFormat1.Click += btnFormat1_Click;
            // 
            // btnFormat2
            // 
            btnFormat2.Location = new Point(198, 332);
            btnFormat2.Name = "btnFormat2";
            btnFormat2.Size = new Size(112, 34);
            btnFormat2.TabIndex = 6;
            btnFormat2.Text = "Format2";
            btnFormat2.UseVisualStyleBackColor = true;
            btnFormat2.Click += btnFormat2_Click;
            // 
            // btnFormat3
            // 
            btnFormat3.Location = new Point(356, 332);
            btnFormat3.Name = "btnFormat3";
            btnFormat3.Size = new Size(112, 34);
            btnFormat3.TabIndex = 7;
            btnFormat3.Text = "Format3";
            btnFormat3.UseVisualStyleBackColor = true;
            btnFormat3.Click += btnFormat3_Click;
            // 
            // btnFormat4
            // 
            btnFormat4.Location = new Point(493, 332);
            btnFormat4.Name = "btnFormat4";
            btnFormat4.Size = new Size(112, 34);
            btnFormat4.TabIndex = 8;
            btnFormat4.Text = "Format4";
            btnFormat4.UseVisualStyleBackColor = true;
            btnFormat4.Click += btnFormat4_Click;
            // 
            // btnFormat5
            // 
            btnFormat5.Location = new Point(641, 332);
            btnFormat5.Name = "btnFormat5";
            btnFormat5.Size = new Size(112, 34);
            btnFormat5.TabIndex = 9;
            btnFormat5.Text = "Format5";
            btnFormat5.UseVisualStyleBackColor = true;
            btnFormat5.Click += btnFormat5_Click;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(330, 44);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(150, 31);
            txtTitle.TabIndex = 10;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(330, 193);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(150, 31);
            txtLastName.TabIndex = 11;
            // 
            // txtMiddleName
            // 
            txtMiddleName.Location = new Point(330, 144);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(150, 31);
            txtMiddleName.TabIndex = 12;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(330, 95);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(150, 31);
            txtFirstName.TabIndex = 13;
            // 
            // NameFormatter
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtFirstName);
            Controls.Add(txtMiddleName);
            Controls.Add(txtLastName);
            Controls.Add(txtTitle);
            Controls.Add(btnFormat5);
            Controls.Add(btnFormat4);
            Controls.Add(btnFormat3);
            Controls.Add(btnFormat2);
            Controls.Add(btnFormat1);
            Controls.Add(lblResult);
            Controls.Add(FirstNamelabel);
            Controls.Add(middaleNamelabel);
            Controls.Add(lastNamelabel);
            Controls.Add(Titlenamelabel);
            Name = "NameFormatter";
            Text = "NameFormatter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Titlenamelabel;
        private Label lastNamelabel;
        private Label middaleNamelabel;
        private Label FirstNamelabel;
        private Label lblResult;
        private Button btnFormat1;
        private Button btnFormat2;
        private Button btnFormat3;
        private Button btnFormat4;
        private Button btnFormat5;
        private TextBox txtTitle;
        private TextBox txtLastName;
        private TextBox txtMiddleName;
        private TextBox txtFirstName;
    }
}