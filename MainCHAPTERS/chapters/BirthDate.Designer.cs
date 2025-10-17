namespace MainCHAPTERS
{
    partial class BirthDate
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
            dayOfWeekPromptLabel = new Label();
            monthPromptLabel = new Label();
            dayOfmonthPromptLabel = new Label();
            yearPromptLabel = new Label();
            dateOutputLabel = new Label();
            showDateButton = new Button();
            exitButton = new Button();
            clearButton = new Button();
            dayOfWeekTextBox = new TextBox();
            yearTextBox = new TextBox();
            dayOfMonthTextBox = new TextBox();
            monthTextBox = new TextBox();
            SuspendLayout();
            // 
            // dayOfWeekPromptLabel
            // 
            dayOfWeekPromptLabel.AutoSize = true;
            dayOfWeekPromptLabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dayOfWeekPromptLabel.Location = new Point(79, 68);
            dayOfWeekPromptLabel.Name = "dayOfWeekPromptLabel";
            dayOfWeekPromptLabel.Size = new Size(251, 23);
            dayOfWeekPromptLabel.TabIndex = 0;
            dayOfWeekPromptLabel.Text = "Enter the day of the week";
            dayOfWeekPromptLabel.Click += dayOfWeekPromptLabel_Click;
            // 
            // monthPromptLabel
            // 
            monthPromptLabel.AutoSize = true;
            monthPromptLabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            monthPromptLabel.Location = new Point(79, 124);
            monthPromptLabel.Name = "monthPromptLabel";
            monthPromptLabel.Size = new Size(281, 23);
            monthPromptLabel.TabIndex = 1;
            monthPromptLabel.Text = "Enter the name of the month";
            // 
            // dayOfmonthPromptLabel
            // 
            dayOfmonthPromptLabel.AutoSize = true;
            dayOfmonthPromptLabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dayOfmonthPromptLabel.Location = new Point(79, 175);
            dayOfmonthPromptLabel.Name = "dayOfmonthPromptLabel";
            dayOfmonthPromptLabel.Size = new Size(306, 23);
            dayOfmonthPromptLabel.TabIndex = 2;
            dayOfmonthPromptLabel.Text = "Enter the numeric of the month";
            // 
            // yearPromptLabel
            // 
            yearPromptLabel.AutoSize = true;
            yearPromptLabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            yearPromptLabel.Location = new Point(79, 227);
            yearPromptLabel.Name = "yearPromptLabel";
            yearPromptLabel.Size = new Size(146, 23);
            yearPromptLabel.TabIndex = 3;
            yearPromptLabel.Text = "Enter the year";
            // 
            // dateOutputLabel
            // 
            dateOutputLabel.BackColor = Color.Silver;
            dateOutputLabel.BorderStyle = BorderStyle.FixedSingle;
            dateOutputLabel.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateOutputLabel.ForeColor = Color.White;
            dateOutputLabel.Location = new Point(79, 292);
            dateOutputLabel.Name = "dateOutputLabel";
            dateOutputLabel.Size = new Size(527, 39);
            dateOutputLabel.TabIndex = 4;
            dateOutputLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // showDateButton
            // 
            showDateButton.BackColor = Color.Silver;
            showDateButton.Location = new Point(143, 372);
            showDateButton.Name = "showDateButton";
            showDateButton.Size = new Size(107, 37);
            showDateButton.TabIndex = 5;
            showDateButton.Text = "Show Date";
            showDateButton.UseVisualStyleBackColor = false;
            showDateButton.Click += showDateButton_Click;
            // 
            // exitButton
            // 
            exitButton.BackColor = Color.Silver;
            exitButton.Location = new Point(423, 372);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(107, 37);
            exitButton.TabIndex = 6;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = false;
            exitButton.Click += exitButton_Click;
            // 
            // clearButton
            // 
            clearButton.BackColor = Color.Silver;
            clearButton.Location = new Point(278, 372);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(107, 37);
            clearButton.TabIndex = 7;
            clearButton.Text = "Clear";
            clearButton.UseVisualStyleBackColor = false;
            clearButton.Click += clearButton_Click;
            // 
            // dayOfWeekTextBox
            // 
            dayOfWeekTextBox.Location = new Point(456, 60);
            dayOfWeekTextBox.Name = "dayOfWeekTextBox";
            dayOfWeekTextBox.Size = new Size(150, 31);
            dayOfWeekTextBox.TabIndex = 8;
            // 
            // yearTextBox
            // 
            yearTextBox.Location = new Point(456, 227);
            yearTextBox.Name = "yearTextBox";
            yearTextBox.Size = new Size(150, 31);
            yearTextBox.TabIndex = 9;
            // 
            // dayOfMonthTextBox
            // 
            dayOfMonthTextBox.Location = new Point(456, 173);
            dayOfMonthTextBox.Name = "dayOfMonthTextBox";
            dayOfMonthTextBox.Size = new Size(150, 31);
            dayOfMonthTextBox.TabIndex = 10;
            // 
            // monthTextBox
            // 
            monthTextBox.Location = new Point(456, 116);
            monthTextBox.Name = "monthTextBox";
            monthTextBox.Size = new Size(150, 31);
            monthTextBox.TabIndex = 11;
            // 
            // BirthDate
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(monthTextBox);
            Controls.Add(dayOfMonthTextBox);
            Controls.Add(yearTextBox);
            Controls.Add(dayOfWeekTextBox);
            Controls.Add(clearButton);
            Controls.Add(exitButton);
            Controls.Add(showDateButton);
            Controls.Add(dateOutputLabel);
            Controls.Add(yearPromptLabel);
            Controls.Add(dayOfmonthPromptLabel);
            Controls.Add(monthPromptLabel);
            Controls.Add(dayOfWeekPromptLabel);
            Name = "BirthDate";
            Text = "BirthDate";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label dayOfWeekPromptLabel;
        private Label monthPromptLabel;
        private Label dayOfmonthPromptLabel;
        private Label yearPromptLabel;
        private Label dateOutputLabel;
        private Button showDateButton;
        private Button exitButton;
        private Button clearButton;
        private TextBox dayOfWeekTextBox;
        private TextBox yearTextBox;
        private TextBox dayOfMonthTextBox;
        private TextBox monthTextBox;
    }
}