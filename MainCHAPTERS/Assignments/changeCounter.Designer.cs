namespace MainCHAPTERS
{
    partial class changeCounter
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
            fiveCentsPictureBox = new PictureBox();
            tenCentsPictureBox = new PictureBox();
            twentyFiveCentsPictureBox = new PictureBox();
            fiftyCentsPictureBox = new PictureBox();
            instructionLabel = new Label();
            outputDescriptionLabel = new Label();
            totalLabel = new Label();
            exitButton = new Button();
            ((System.ComponentModel.ISupportInitialize)fiveCentsPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tenCentsPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)twentyFiveCentsPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fiftyCentsPictureBox).BeginInit();
            SuspendLayout();
            // 
            // fiveCentsPictureBox
            // 
            fiveCentsPictureBox.Image = Properties.Resources._51;
            fiveCentsPictureBox.Location = new Point(62, 22);
            fiveCentsPictureBox.Name = "fiveCentsPictureBox";
            fiveCentsPictureBox.Size = new Size(205, 152);
            fiveCentsPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            fiveCentsPictureBox.TabIndex = 0;
            fiveCentsPictureBox.TabStop = false;
            fiveCentsPictureBox.Click += fiveCentsPictureBox_Click;
            // 
            // tenCentsPictureBox
            // 
            tenCentsPictureBox.Image = Properties.Resources._10;
            tenCentsPictureBox.Location = new Point(349, 23);
            tenCentsPictureBox.Name = "tenCentsPictureBox";
            tenCentsPictureBox.Size = new Size(199, 151);
            tenCentsPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            tenCentsPictureBox.TabIndex = 1;
            tenCentsPictureBox.TabStop = false;
            tenCentsPictureBox.Click += tenCentsPictureBox_Click;
            // 
            // twentyFiveCentsPictureBox
            // 
            twentyFiveCentsPictureBox.Image = Properties.Resources._25;
            twentyFiveCentsPictureBox.Location = new Point(62, 190);
            twentyFiveCentsPictureBox.Name = "twentyFiveCentsPictureBox";
            twentyFiveCentsPictureBox.Size = new Size(205, 189);
            twentyFiveCentsPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            twentyFiveCentsPictureBox.TabIndex = 2;
            twentyFiveCentsPictureBox.TabStop = false;
            twentyFiveCentsPictureBox.Click += twentyFiveCentsPictureBox_Click;
            // 
            // fiftyCentsPictureBox
            // 
            fiftyCentsPictureBox.Image = Properties.Resources._50;
            fiftyCentsPictureBox.Location = new Point(355, 192);
            fiftyCentsPictureBox.Name = "fiftyCentsPictureBox";
            fiftyCentsPictureBox.Size = new Size(193, 187);
            fiftyCentsPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            fiftyCentsPictureBox.TabIndex = 3;
            fiftyCentsPictureBox.TabStop = false;
            fiftyCentsPictureBox.Click += fiftyCentsPictureBox_Click;
            // 
            // instructionLabel
            // 
            instructionLabel.AutoSize = true;
            instructionLabel.Font = new Font("Century", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            instructionLabel.Location = new Point(575, 22);
            instructionLabel.Name = "instructionLabel";
            instructionLabel.Size = new Size(147, 22);
            instructionLabel.TabIndex = 4;
            instructionLabel.Text = "Click the Coines";
            instructionLabel.Click += instructionLabel_Click;
            // 
            // outputDescriptionLabel
            // 
            outputDescriptionLabel.AutoSize = true;
            outputDescriptionLabel.Font = new Font("Century", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            outputDescriptionLabel.Location = new Point(655, 140);
            outputDescriptionLabel.Name = "outputDescriptionLabel";
            outputDescriptionLabel.Size = new Size(54, 22);
            outputDescriptionLabel.TabIndex = 5;
            outputDescriptionLabel.Text = "Total";
            // 
            // totalLabel
            // 
            totalLabel.BorderStyle = BorderStyle.FixedSingle;
            totalLabel.Font = new Font("Century", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            totalLabel.Location = new Point(655, 190);
            totalLabel.Name = "totalLabel";
            totalLabel.Size = new Size(108, 29);
            totalLabel.TabIndex = 6;
            // 
            // exitButton
            // 
            exitButton.BackColor = Color.Silver;
            exitButton.Location = new Point(264, 404);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(112, 34);
            exitButton.TabIndex = 7;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = false;
            exitButton.Click += exitButton_Click;
            // 
            // changeCounter
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(800, 450);
            Controls.Add(exitButton);
            Controls.Add(totalLabel);
            Controls.Add(outputDescriptionLabel);
            Controls.Add(instructionLabel);
            Controls.Add(fiftyCentsPictureBox);
            Controls.Add(twentyFiveCentsPictureBox);
            Controls.Add(tenCentsPictureBox);
            Controls.Add(fiveCentsPictureBox);
            Name = "changeCounter";
            Text = "changeCounter";
            ((System.ComponentModel.ISupportInitialize)fiveCentsPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)tenCentsPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)twentyFiveCentsPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)fiftyCentsPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox fiveCentsPictureBox;
        private PictureBox tenCentsPictureBox;
        private PictureBox twentyFiveCentsPictureBox;
        private PictureBox fiftyCentsPictureBox;
        private Label instructionLabel;
        private Label outputDescriptionLabel;
        private Label totalLabel;
        private Button exitButton;
    }
}