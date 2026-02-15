namespace DynamicMovies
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
            this.Label6 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.overListBox = new System.Windows.Forms.ListBox();
            this.baseListBox = new System.Windows.Forms.ListBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.baseTextBox = new System.Windows.Forms.TextBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.Label5 = new System.Windows.Forms.Label();
            this.GroupBox1 = new System.Windows.Forms.GroupBox();
            this.addMovieButton = new System.Windows.Forms.Button();
            this.baseCheckBox = new System.Windows.Forms.CheckBox();
            this.grpMovieTime = new System.Windows.Forms.GroupBox();
            this.overCheckBox = new System.Windows.Forms.CheckBox();
            this.totalButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.outputLabel = new System.Windows.Forms.Label();
            this.nameListBox = new System.Windows.Forms.ListBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.GroupBox1.SuspendLayout();
            this.grpMovieTime.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.Location = new System.Drawing.Point(230, 204);
            this.Label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(26, 16);
            this.Label6.TabIndex = 50;
            this.Label6.Text = "OT";
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Location = new System.Drawing.Point(45, 203);
            this.Label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(44, 16);
            this.Label4.TabIndex = 48;
            this.Label4.Text = "Name";
            // 
            // overListBox
            // 
            this.overListBox.FormattingEnabled = true;
            this.overListBox.ItemHeight = 16;
            this.overListBox.Items.AddRange(new object[] {
            "5",
            "0",
            "0",
            "11"});
            this.overListBox.Location = new System.Drawing.Point(222, 224);
            this.overListBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.overListBox.Name = "overListBox";
            this.overListBox.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.overListBox.Size = new System.Drawing.Size(43, 164);
            this.overListBox.TabIndex = 47;
            // 
            // baseListBox
            // 
            this.baseListBox.FormattingEnabled = true;
            this.baseListBox.ItemHeight = 16;
            this.baseListBox.Items.AddRange(new object[] {
            "40",
            "25",
            "31",
            "40"});
            this.baseListBox.Location = new System.Drawing.Point(174, 224);
            this.baseListBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.baseListBox.Name = "baseListBox";
            this.baseListBox.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.baseListBox.Size = new System.Drawing.Size(39, 164);
            this.baseListBox.TabIndex = 46;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Location = new System.Drawing.Point(11, 69);
            this.Label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(93, 16);
            this.Label2.TabIndex = 35;
            this.Label2.Text = "Hours worked:";
            // 
            // baseTextBox
            // 
            this.baseTextBox.Location = new System.Drawing.Point(151, 66);
            this.baseTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.baseTextBox.Name = "baseTextBox";
            this.baseTextBox.Size = new System.Drawing.Size(33, 22);
            this.baseTextBox.TabIndex = 1;
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Location = new System.Drawing.Point(11, 37);
            this.Label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(47, 16);
            this.Label1.TabIndex = 33;
            this.Label1.Text = "Name:";
            // 
            // nameTextBox
            // 
            this.nameTextBox.Location = new System.Drawing.Point(71, 34);
            this.nameTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(113, 22);
            this.nameTextBox.TabIndex = 0;
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Location = new System.Drawing.Point(174, 203);
            this.Label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(39, 16);
            this.Label5.TabIndex = 49;
            this.Label5.Text = "Base";
            // 
            // GroupBox1
            // 
            this.GroupBox1.Controls.Add(this.Label2);
            this.GroupBox1.Controls.Add(this.baseTextBox);
            this.GroupBox1.Controls.Add(this.Label1);
            this.GroupBox1.Controls.Add(this.nameTextBox);
            this.GroupBox1.Controls.Add(this.addMovieButton);
            this.GroupBox1.Location = new System.Drawing.Point(285, 37);
            this.GroupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.GroupBox1.Name = "GroupBox1";
            this.GroupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.GroupBox1.Size = new System.Drawing.Size(203, 160);
            this.GroupBox1.TabIndex = 39;
            this.GroupBox1.TabStop = false;
            this.GroupBox1.Text = "Employee Hours";
            // 
            // addMovieButton
            // 
            this.addMovieButton.Location = new System.Drawing.Point(24, 109);
            this.addMovieButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.addMovieButton.Name = "addMovieButton";
            this.addMovieButton.Size = new System.Drawing.Size(151, 25);
            this.addMovieButton.TabIndex = 3;
            this.addMovieButton.Text = "Add ";
            this.addMovieButton.UseVisualStyleBackColor = true;
            this.addMovieButton.Click += new System.EventHandler(this.addMovieButton_Click);
            // 
            // baseCheckBox
            // 
            this.baseCheckBox.AutoSize = true;
            this.baseCheckBox.Location = new System.Drawing.Point(23, 23);
            this.baseCheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.baseCheckBox.Name = "baseCheckBox";
            this.baseCheckBox.Size = new System.Drawing.Size(88, 20);
            this.baseCheckBox.TabIndex = 29;
            this.baseCheckBox.Text = "Base Pay";
            this.baseCheckBox.UseVisualStyleBackColor = true;
            // 
            // grpMovieTime
            // 
            this.grpMovieTime.Controls.Add(this.baseCheckBox);
            this.grpMovieTime.Controls.Add(this.overCheckBox);
            this.grpMovieTime.Controls.Add(this.totalButton);
            this.grpMovieTime.Location = new System.Drawing.Point(286, 222);
            this.grpMovieTime.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpMovieTime.Name = "grpMovieTime";
            this.grpMovieTime.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpMovieTime.Size = new System.Drawing.Size(201, 128);
            this.grpMovieTime.TabIndex = 41;
            this.grpMovieTime.TabStop = false;
            this.grpMovieTime.Text = "Payroll";
            // 
            // overCheckBox
            // 
            this.overCheckBox.AutoSize = true;
            this.overCheckBox.Location = new System.Drawing.Point(23, 52);
            this.overCheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.overCheckBox.Name = "overCheckBox";
            this.overCheckBox.Size = new System.Drawing.Size(83, 20);
            this.overCheckBox.TabIndex = 28;
            this.overCheckBox.Text = "Overtime";
            this.overCheckBox.UseVisualStyleBackColor = true;
            // 
            // totalButton
            // 
            this.totalButton.Location = new System.Drawing.Point(13, 80);
            this.totalButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.totalButton.Name = "totalButton";
            this.totalButton.Size = new System.Drawing.Size(172, 36);
            this.totalButton.TabIndex = 0;
            this.totalButton.Text = "Total Payroll";
            this.totalButton.UseVisualStyleBackColor = true;
            this.totalButton.Click += new System.EventHandler(this.totalButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.Location = new System.Drawing.Point(301, 359);
            this.clearButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(172, 30);
            this.clearButton.TabIndex = 40;
            this.clearButton.Text = "Clear Names";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // outputLabel
            // 
            this.outputLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.outputLabel.Location = new System.Drawing.Point(38, 410);
            this.outputLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.outputLabel.Name = "outputLabel";
            this.outputLabel.Size = new System.Drawing.Size(439, 46);
            this.outputLabel.TabIndex = 45;
            this.outputLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nameListBox
            // 
            this.nameListBox.FormattingEnabled = true;
            this.nameListBox.ItemHeight = 16;
            this.nameListBox.Items.AddRange(new object[] {
            "James",
            "Troy",
            "Paul",
            "Gary"});
            this.nameListBox.Location = new System.Drawing.Point(38, 224);
            this.nameListBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nameListBox.Name = "nameListBox";
            this.nameListBox.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.nameListBox.Size = new System.Drawing.Size(127, 164);
            this.nameListBox.TabIndex = 44;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DynamicMovies.Properties.Resources.SmallBusinessOwner;
            this.pictureBox1.Location = new System.Drawing.Point(38, 37);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(228, 160);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 51;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(525, 501);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Label6);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.overListBox);
            this.Controls.Add(this.baseListBox);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.GroupBox1);
            this.Controls.Add(this.grpMovieTime);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.outputLabel);
            this.Controls.Add(this.nameListBox);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Payroll Calculator";
            this.GroupBox1.ResumeLayout(false);
            this.GroupBox1.PerformLayout();
            this.grpMovieTime.ResumeLayout(false);
            this.grpMovieTime.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.ListBox overListBox;
        internal System.Windows.Forms.ListBox baseListBox;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.TextBox baseTextBox;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.TextBox nameTextBox;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.GroupBox GroupBox1;
        internal System.Windows.Forms.Button addMovieButton;
        internal System.Windows.Forms.CheckBox baseCheckBox;
        internal System.Windows.Forms.GroupBox grpMovieTime;
        internal System.Windows.Forms.CheckBox overCheckBox;
        internal System.Windows.Forms.Button totalButton;
        internal System.Windows.Forms.Button clearButton;
        internal System.Windows.Forms.Label outputLabel;
        internal System.Windows.Forms.ListBox nameListBox;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

