namespace MainCHAPTERS
{
    partial class myformation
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
            lblName = new Label();
            txtName = new TextBox();
            txtAddress = new TextBox();
            txtID = new TextBox();
            lblID = new Label();
            lblAddress = new Label();
            lblUniversity = new Label();
            txtUniversity = new TextBox();
            pictureBox = new PictureBox();
            btnLoadImage = new Button();
            btnShowInfo = new Button();
            lblOutput = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.FromArgb(255, 192, 128);
            lblName.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblName.Location = new Point(30, 67);
            lblName.Name = "lblName";
            lblName.Size = new Size(166, 23);
            lblName.TabIndex = 0;
            lblName.Text = "Enter the Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(63, 40);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 31);
            txtName.TabIndex = 1;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(63, 155);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(150, 31);
            txtAddress.TabIndex = 2;
            // 
            // txtID
            // 
            txtID.Location = new Point(63, 95);
            txtID.Name = "txtID";
            txtID.Size = new Size(150, 31);
            txtID.TabIndex = 3;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.BackColor = Color.FromArgb(255, 192, 128);
            lblID.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblID.Location = new Point(30, 130);
            lblID.Name = "lblID";
            lblID.Size = new Size(135, 23);
            lblID.TabIndex = 4;
            lblID.Text = "Enter the ID:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.BackColor = Color.FromArgb(255, 192, 128);
            lblAddress.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(30, 186);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(184, 23);
            lblAddress.TabIndex = 5;
            lblAddress.Text = "Enter the Address:";
            // 
            // lblUniversity
            // 
            lblUniversity.AutoSize = true;
            lblUniversity.BackColor = Color.FromArgb(255, 192, 128);
            lblUniversity.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUniversity.Location = new Point(30, 240);
            lblUniversity.Name = "lblUniversity";
            lblUniversity.Size = new Size(209, 23);
            lblUniversity.TabIndex = 6;
            lblUniversity.Text = "Enter the University:";
            // 
            // txtUniversity
            // 
            txtUniversity.Location = new Point(63, 209);
            txtUniversity.Name = "txtUniversity";
            txtUniversity.Size = new Size(150, 31);
            txtUniversity.TabIndex = 7;
            // 
            // pictureBox
            // 
            pictureBox.Location = new Point(30, 289);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(150, 75);
            pictureBox.TabIndex = 8;
            pictureBox.TabStop = false;
            // 
            // btnLoadImage
            // 
            btnLoadImage.Location = new Point(63, 278);
            btnLoadImage.Name = "btnLoadImage";
            btnLoadImage.Size = new Size(124, 31);
            btnLoadImage.TabIndex = 9;
            btnLoadImage.Text = "Load Picture";
            btnLoadImage.UseVisualStyleBackColor = true;
            btnLoadImage.Click += btnLoadImage_Click;
            // 
            // btnShowInfo
            // 
            btnShowInfo.Location = new Point(69, 326);
            btnShowInfo.Name = "btnShowInfo";
            btnShowInfo.Size = new Size(118, 34);
            btnShowInfo.TabIndex = 10;
            btnShowInfo.Text = "Show Info";
            btnShowInfo.UseVisualStyleBackColor = true;
            btnShowInfo.Click += btnShowInfo_Click;
            // 
            // lblOutput
            // 
            lblOutput.BackColor = Color.FromArgb(128, 255, 255);
            lblOutput.BorderStyle = BorderStyle.FixedSingle;
            lblOutput.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOutput.Location = new Point(161, 482);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(460, 124);
            lblOutput.TabIndex = 11;
            lblOutput.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 255, 192);
            groupBox1.Controls.Add(pictureBox);
            groupBox1.Controls.Add(lblUniversity);
            groupBox1.Controls.Add(lblAddress);
            groupBox1.Controls.Add(lblID);
            groupBox1.Controls.Add(lblName);
            groupBox1.Location = new Point(53, 33);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(289, 391);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(255, 255, 192);
            groupBox2.Controls.Add(btnShowInfo);
            groupBox2.Controls.Add(btnLoadImage);
            groupBox2.Controls.Add(txtUniversity);
            groupBox2.Controls.Add(txtID);
            groupBox2.Controls.Add(txtAddress);
            groupBox2.Controls.Add(txtName);
            groupBox2.Location = new Point(473, 35);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(277, 384);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // myformation
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 192);
            ClientSize = new Size(800, 628);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblOutput);
            Name = "myformation";
            Text = "myformation";
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private TextBox txtAddress;
        private TextBox txtID;
        private Label lblID;
        private Label lblAddress;
        private Label lblUniversity;
        private TextBox txtUniversity;
        private PictureBox pictureBox;
        private Button btnLoadImage;
        private Button btnShowInfo;
        private Label lblOutput;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
    }
}