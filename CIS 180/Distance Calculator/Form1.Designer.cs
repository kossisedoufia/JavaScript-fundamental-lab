namespace Distance_Calculator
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
            this.label1 = new System.Windows.Forms.Label();
            this.textSpeed = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textHours = new System.Windows.Forms.TextBox();
            this.listOutput = new System.Windows.Forms.ListBox();
            this.calculateButton = new System.Windows.Forms.Button();
            this.exiteButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(49, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Vehicule Speed in MPH:";
            // 
            // textSpeed
            // 
            this.textSpeed.Location = new System.Drawing.Point(218, 61);
            this.textSpeed.Name = "textSpeed";
            this.textSpeed.Size = new System.Drawing.Size(158, 22);
            this.textSpeed.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(88, 112);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Hours Traveled:";
            // 
            // textHours
            // 
            this.textHours.Location = new System.Drawing.Point(218, 106);
            this.textHours.Name = "textHours";
            this.textHours.Size = new System.Drawing.Size(158, 22);
            this.textHours.TabIndex = 3;
            // 
            // listOutput
            // 
            this.listOutput.FormattingEnabled = true;
            this.listOutput.ItemHeight = 16;
            this.listOutput.Location = new System.Drawing.Point(52, 165);
            this.listOutput.Name = "listOutput";
            this.listOutput.Size = new System.Drawing.Size(324, 164);
            this.listOutput.TabIndex = 4;
            // 
            // calculateButton
            // 
            this.calculateButton.Location = new System.Drawing.Point(105, 355);
            this.calculateButton.Name = "calculateButton";
            this.calculateButton.Size = new System.Drawing.Size(87, 32);
            this.calculateButton.TabIndex = 5;
            this.calculateButton.Text = "Calculate";
            this.calculateButton.UseVisualStyleBackColor = true;
            this.calculateButton.Click += new System.EventHandler(this.calculateButton_Click);
            // 
            // exiteButton
            // 
            this.exiteButton.Location = new System.Drawing.Point(199, 355);
            this.exiteButton.Name = "exiteButton";
            this.exiteButton.Size = new System.Drawing.Size(92, 32);
            this.exiteButton.TabIndex = 6;
            this.exiteButton.Text = "Exite";
            this.exiteButton.UseVisualStyleBackColor = true;
            this.exiteButton.Click += new System.EventHandler(this.exiteButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 423);
            this.Controls.Add(this.exiteButton);
            this.Controls.Add(this.calculateButton);
            this.Controls.Add(this.listOutput);
            this.Controls.Add(this.textHours);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textSpeed);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Distance Calculate";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textSpeed;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textHours;
        private System.Windows.Forms.ListBox listOutput;
        private System.Windows.Forms.Button calculateButton;
        private System.Windows.Forms.Button exiteButton;
    }
}

