namespace MainCHAPTERS
{
    partial class salePrice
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
            originalPricePromptLabel = new Label();
            salePriceLabel = new Label();
            outputDescriptionLabel = new Label();
            discPercentagePromptLabel = new Label();
            originalPriceTextBox = new TextBox();
            discountPercentageTextBox = new TextBox();
            calculateButton = new Button();
            exitButton = new Button();
            SuspendLayout();
            // 
            // originalPricePromptLabel
            // 
            originalPricePromptLabel.AutoSize = true;
            originalPricePromptLabel.BackColor = Color.Aqua;
            originalPricePromptLabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            originalPricePromptLabel.ForeColor = Color.Coral;
            originalPricePromptLabel.Location = new Point(94, 99);
            originalPricePromptLabel.Name = "originalPricePromptLabel";
            originalPricePromptLabel.Size = new Size(284, 23);
            originalPricePromptLabel.TabIndex = 0;
            originalPricePromptLabel.Text = "Enter the items original price";
            // 
            // salePriceLabel
            // 
            salePriceLabel.BackColor = Color.Silver;
            salePriceLabel.BorderStyle = BorderStyle.FixedSingle;
            salePriceLabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            salePriceLabel.ForeColor = Color.Yellow;
            salePriceLabel.Location = new Point(414, 196);
            salePriceLabel.Name = "salePriceLabel";
            salePriceLabel.Size = new Size(150, 33);
            salePriceLabel.TabIndex = 1;
            salePriceLabel.TextAlign = ContentAlignment.MiddleCenter;
            salePriceLabel.Click += salePriceLabel_Click;
            // 
            // outputDescriptionLabel
            // 
            outputDescriptionLabel.AutoSize = true;
            outputDescriptionLabel.BackColor = Color.Aqua;
            outputDescriptionLabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            outputDescriptionLabel.ForeColor = Color.Coral;
            outputDescriptionLabel.Location = new Point(94, 206);
            outputDescriptionLabel.Name = "outputDescriptionLabel";
            outputDescriptionLabel.Size = new Size(101, 23);
            outputDescriptionLabel.TabIndex = 2;
            outputDescriptionLabel.Text = "Sale price";
            // 
            // discPercentagePromptLabel
            // 
            discPercentagePromptLabel.AutoSize = true;
            discPercentagePromptLabel.BackColor = Color.Aqua;
            discPercentagePromptLabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            discPercentagePromptLabel.ForeColor = Color.Coral;
            discPercentagePromptLabel.Location = new Point(94, 154);
            discPercentagePromptLabel.Name = "discPercentagePromptLabel";
            discPercentagePromptLabel.Size = new Size(253, 23);
            discPercentagePromptLabel.TabIndex = 3;
            discPercentagePromptLabel.Text = "Enter discount percentage";
            // 
            // originalPriceTextBox
            // 
            originalPriceTextBox.Location = new Point(414, 103);
            originalPriceTextBox.Name = "originalPriceTextBox";
            originalPriceTextBox.Size = new Size(150, 31);
            originalPriceTextBox.TabIndex = 4;
            // 
            // discountPercentageTextBox
            // 
            discountPercentageTextBox.Location = new Point(414, 154);
            discountPercentageTextBox.Name = "discountPercentageTextBox";
            discountPercentageTextBox.Size = new Size(150, 31);
            discountPercentageTextBox.TabIndex = 5;
            // 
            // calculateButton
            // 
            calculateButton.BackColor = Color.Gray;
            calculateButton.Location = new Point(116, 310);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(96, 59);
            calculateButton.TabIndex = 6;
            calculateButton.Text = "Calculate Sale Price";
            calculateButton.UseVisualStyleBackColor = false;
            calculateButton.Click += calculateButton_Click;
            // 
            // exitButton
            // 
            exitButton.BackColor = Color.Gray;
            exitButton.Location = new Point(282, 310);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(96, 59);
            exitButton.TabIndex = 7;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = false;
            exitButton.Click += exitButton_Click;
            // 
            // salePrice
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(800, 450);
            Controls.Add(exitButton);
            Controls.Add(calculateButton);
            Controls.Add(discountPercentageTextBox);
            Controls.Add(originalPriceTextBox);
            Controls.Add(discPercentagePromptLabel);
            Controls.Add(outputDescriptionLabel);
            Controls.Add(salePriceLabel);
            Controls.Add(originalPricePromptLabel);
            Name = "salePrice";
            Text = "salePrice";
            Load += salePrice_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label originalPricePromptLabel;
        private Label salePriceLabel;
        private Label outputDescriptionLabel;
        private Label discPercentagePromptLabel;
        private TextBox originalPriceTextBox;
        private TextBox discountPercentageTextBox;
        private Button calculateButton;
        private Button exitButton;
    }
}