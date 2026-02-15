namespace NewCar
{
    partial class Form1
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
            this.Label1 = new System.Windows.Forms.Label();
            this.GroupBox1 = new System.Windows.Forms.GroupBox();
            this.illinoisRadioButton = new System.Windows.Forms.RadioButton();
            this.otherRadioButton = new System.Windows.Forms.RadioButton();
            this.missouriRadioButton = new System.Windows.Forms.RadioButton();
            this.optionsCheckBox = new System.Windows.Forms.CheckBox();
            this.baseTextBox = new System.Windows.Forms.TextBox();
            this.lblStateDescription = new System.Windows.Forms.Label();
            this.clearButton = new System.Windows.Forms.Button();
            this.lblTotalDescription = new System.Windows.Forms.Label();
            this.totalLabel = new System.Windows.Forms.Label();
            this.lblTaxDescription = new System.Windows.Forms.Label();
            this.taxLabel = new System.Windows.Forms.Label();
            this.lblBaseDesciption = new System.Windows.Forms.Label();
            this.calculateButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.GroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.Location = new System.Drawing.Point(60, 77);
            this.Label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(204, 18);
            this.Label1.TabIndex = 76;
            this.Label1.Text = "Options Package ($5000) ";
            // 
            // GroupBox1
            // 
            this.GroupBox1.Controls.Add(this.illinoisRadioButton);
            this.GroupBox1.Controls.Add(this.otherRadioButton);
            this.GroupBox1.Controls.Add(this.missouriRadioButton);
            this.GroupBox1.Location = new System.Drawing.Point(174, 96);
            this.GroupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.GroupBox1.Name = "GroupBox1";
            this.GroupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.GroupBox1.Size = new System.Drawing.Size(190, 44);
            this.GroupBox1.TabIndex = 74;
            this.GroupBox1.TabStop = false;
            // 
            // illinoisRadioButton
            // 
            this.illinoisRadioButton.AutoSize = true;
            this.illinoisRadioButton.Checked = true;
            this.illinoisRadioButton.Location = new System.Drawing.Point(8, 12);
            this.illinoisRadioButton.Margin = new System.Windows.Forms.Padding(4);
            this.illinoisRadioButton.Name = "illinoisRadioButton";
            this.illinoisRadioButton.Size = new System.Drawing.Size(38, 20);
            this.illinoisRadioButton.TabIndex = 15;
            this.illinoisRadioButton.TabStop = true;
            this.illinoisRadioButton.Text = "IL";
            this.illinoisRadioButton.UseVisualStyleBackColor = true;
            // 
            // otherRadioButton
            // 
            this.otherRadioButton.AutoSize = true;
            this.otherRadioButton.Location = new System.Drawing.Point(110, 12);
            this.otherRadioButton.Margin = new System.Windows.Forms.Padding(4);
            this.otherRadioButton.Name = "otherRadioButton";
            this.otherRadioButton.Size = new System.Drawing.Size(60, 20);
            this.otherRadioButton.TabIndex = 18;
            this.otherRadioButton.Text = "Other";
            this.otherRadioButton.UseVisualStyleBackColor = true;
            // 
            // missouriRadioButton
            // 
            this.missouriRadioButton.AutoSize = true;
            this.missouriRadioButton.Location = new System.Drawing.Point(56, 12);
            this.missouriRadioButton.Margin = new System.Windows.Forms.Padding(4);
            this.missouriRadioButton.Name = "missouriRadioButton";
            this.missouriRadioButton.Size = new System.Drawing.Size(49, 20);
            this.missouriRadioButton.TabIndex = 16;
            this.missouriRadioButton.Text = "MO";
            this.missouriRadioButton.UseVisualStyleBackColor = true;
            // 
            // optionsCheckBox
            // 
            this.optionsCheckBox.AutoSize = true;
            this.optionsCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.optionsCheckBox.Location = new System.Drawing.Point(345, 75);
            this.optionsCheckBox.Margin = new System.Windows.Forms.Padding(4);
            this.optionsCheckBox.Name = "optionsCheckBox";
            this.optionsCheckBox.Size = new System.Drawing.Size(18, 17);
            this.optionsCheckBox.TabIndex = 75;
            this.optionsCheckBox.UseVisualStyleBackColor = true;
            // 
            // baseTextBox
            // 
            this.baseTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.baseTextBox.Location = new System.Drawing.Point(220, 37);
            this.baseTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.baseTextBox.Name = "baseTextBox";
            this.baseTextBox.Size = new System.Drawing.Size(144, 30);
            this.baseTextBox.TabIndex = 64;
            this.baseTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblStateDescription
            // 
            this.lblStateDescription.AutoSize = true;
            this.lblStateDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStateDescription.Location = new System.Drawing.Point(116, 110);
            this.lblStateDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStateDescription.Name = "lblStateDescription";
            this.lblStateDescription.Size = new System.Drawing.Size(59, 20);
            this.lblStateDescription.TabIndex = 69;
            this.lblStateDescription.Text = "State:";
            // 
            // clearButton
            // 
            this.clearButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearButton.Location = new System.Drawing.Point(182, 229);
            this.clearButton.Margin = new System.Windows.Forms.Padding(4);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(88, 28);
            this.clearButton.TabIndex = 72;
            this.clearButton.Text = "Clear";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // lblTotalDescription
            // 
            this.lblTotalDescription.AutoSize = true;
            this.lblTotalDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalDescription.Location = new System.Drawing.Point(60, 184);
            this.lblTotalDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalDescription.Name = "lblTotalDescription";
            this.lblTotalDescription.Size = new System.Drawing.Size(107, 20);
            this.lblTotalDescription.TabIndex = 71;
            this.lblTotalDescription.Text = "Total Price:";
            // 
            // totalLabel
            // 
            this.totalLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.totalLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalLabel.Location = new System.Drawing.Point(220, 184);
            this.totalLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(146, 28);
            this.totalLabel.TabIndex = 70;
            this.totalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTaxDescription
            // 
            this.lblTaxDescription.AutoSize = true;
            this.lblTaxDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTaxDescription.Location = new System.Drawing.Point(129, 155);
            this.lblTaxDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTaxDescription.Name = "lblTaxDescription";
            this.lblTaxDescription.Size = new System.Drawing.Size(45, 20);
            this.lblTaxDescription.TabIndex = 68;
            this.lblTaxDescription.Text = "Tax:";
            // 
            // taxLabel
            // 
            this.taxLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.taxLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.taxLabel.Location = new System.Drawing.Point(220, 155);
            this.taxLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.taxLabel.Name = "taxLabel";
            this.taxLabel.Size = new System.Drawing.Size(146, 28);
            this.taxLabel.TabIndex = 67;
            this.taxLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBaseDesciption
            // 
            this.lblBaseDesciption.AutoSize = true;
            this.lblBaseDesciption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaseDesciption.Location = new System.Drawing.Point(58, 40);
            this.lblBaseDesciption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBaseDesciption.Name = "lblBaseDesciption";
            this.lblBaseDesciption.Size = new System.Drawing.Size(108, 20);
            this.lblBaseDesciption.TabIndex = 66;
            this.lblBaseDesciption.Text = "Base Price:";
            // 
            // calculateButton
            // 
            this.calculateButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calculateButton.Location = new System.Drawing.Point(41, 229);
            this.calculateButton.Margin = new System.Windows.Forms.Padding(4);
            this.calculateButton.Name = "calculateButton";
            this.calculateButton.Size = new System.Drawing.Size(133, 28);
            this.calculateButton.TabIndex = 65;
            this.calculateButton.Text = "Calculate";
            this.calculateButton.UseVisualStyleBackColor = true;
            this.calculateButton.Click += new System.EventHandler(this.calculateButton_Click);
            // 
            // exitButton
            // 
            this.exitButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exitButton.Location = new System.Drawing.Point(278, 229);
            this.exitButton.Margin = new System.Windows.Forms.Padding(4);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(80, 28);
            this.exitButton.TabIndex = 73;
            this.exitButton.Text = "Exit";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(432, 303);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.GroupBox1);
            this.Controls.Add(this.optionsCheckBox);
            this.Controls.Add(this.baseTextBox);
            this.Controls.Add(this.lblStateDescription);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.lblTotalDescription);
            this.Controls.Add(this.totalLabel);
            this.Controls.Add(this.lblTaxDescription);
            this.Controls.Add(this.taxLabel);
            this.Controls.Add(this.lblBaseDesciption);
            this.Controls.Add(this.calculateButton);
            this.Controls.Add(this.exitButton);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "New Car";
            this.GroupBox1.ResumeLayout(false);
            this.GroupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.GroupBox GroupBox1;
        internal System.Windows.Forms.RadioButton illinoisRadioButton;
        internal System.Windows.Forms.RadioButton otherRadioButton;
        internal System.Windows.Forms.RadioButton missouriRadioButton;
        internal System.Windows.Forms.CheckBox optionsCheckBox;
        internal System.Windows.Forms.TextBox baseTextBox;
        internal System.Windows.Forms.Label lblStateDescription;
        internal System.Windows.Forms.Button clearButton;
        internal System.Windows.Forms.Label lblTotalDescription;
        internal System.Windows.Forms.Label totalLabel;
        internal System.Windows.Forms.Label lblTaxDescription;
        internal System.Windows.Forms.Label taxLabel;
        internal System.Windows.Forms.Label lblBaseDesciption;
        internal System.Windows.Forms.Button calculateButton;
        internal System.Windows.Forms.Button exitButton;
    }
}