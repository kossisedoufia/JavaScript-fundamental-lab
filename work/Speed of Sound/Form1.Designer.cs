namespace Speed_of_Sound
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
            this.textDistance = new System.Windows.Forms.TextBox();
            this.groupBox = new System.Windows.Forms.GroupBox();
            this.radSteel = new System.Windows.Forms.RadioButton();
            this.radWater = new System.Windows.Forms.RadioButton();
            this.radAir = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.labelTime = new System.Windows.Forms.Label();
            this.calculateButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.groupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(61, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Enter a Distance ( in feet ):";
            // 
            // textDistance
            // 
            this.textDistance.Location = new System.Drawing.Point(240, 52);
            this.textDistance.Name = "textDistance";
            this.textDistance.Size = new System.Drawing.Size(130, 22);
            this.textDistance.TabIndex = 1;
            // 
            // groupBox
            // 
            this.groupBox.Controls.Add(this.radSteel);
            this.groupBox.Controls.Add(this.radWater);
            this.groupBox.Controls.Add(this.radAir);
            this.groupBox.Location = new System.Drawing.Point(88, 94);
            this.groupBox.Name = "groupBox";
            this.groupBox.Size = new System.Drawing.Size(282, 90);
            this.groupBox.TabIndex = 2;
            this.groupBox.TabStop = false;
            this.groupBox.Text = "Select a Meduim ( to detrermine speed)";
            // 
            // radSteel
            // 
            this.radSteel.AutoSize = true;
            this.radSteel.Location = new System.Drawing.Point(203, 39);
            this.radSteel.Name = "radSteel";
            this.radSteel.Size = new System.Drawing.Size(59, 20);
            this.radSteel.TabIndex = 2;
            this.radSteel.TabStop = true;
            this.radSteel.Text = "Steel";
            this.radSteel.UseVisualStyleBackColor = true;
            // 
            // radWater
            // 
            this.radWater.AutoSize = true;
            this.radWater.Location = new System.Drawing.Point(107, 38);
            this.radWater.Name = "radWater";
            this.radWater.Size = new System.Drawing.Size(64, 20);
            this.radWater.TabIndex = 1;
            this.radWater.TabStop = true;
            this.radWater.Text = "Water";
            this.radWater.UseVisualStyleBackColor = true;
            // 
            // radAir
            // 
            this.radAir.AutoSize = true;
            this.radAir.Location = new System.Drawing.Point(23, 39);
            this.radAir.Name = "radAir";
            this.radAir.Size = new System.Drawing.Size(44, 20);
            this.radAir.TabIndex = 0;
            this.radAir.TabStop = true;
            this.radAir.Text = "Air";
            this.radAir.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(85, 206);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(157, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Total Time ( in seconds ):";
            // 
            // labelTime
            // 
            this.labelTime.Location = new System.Drawing.Point(248, 206);
            this.labelTime.Name = "labelTime";
            this.labelTime.Size = new System.Drawing.Size(117, 16);
            this.labelTime.TabIndex = 4;
            // 
            // calculateButton
            // 
            this.calculateButton.Location = new System.Drawing.Point(70, 261);
            this.calculateButton.Name = "calculateButton";
            this.calculateButton.Size = new System.Drawing.Size(85, 34);
            this.calculateButton.TabIndex = 5;
            this.calculateButton.Text = "Calculate";
            this.calculateButton.UseVisualStyleBackColor = true;
            this.calculateButton.Click += new System.EventHandler(this.calculateButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.Location = new System.Drawing.Point(185, 261);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(85, 34);
            this.clearButton.TabIndex = 6;
            this.clearButton.Text = "Clear";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(291, 261);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(85, 34);
            this.exitButton.TabIndex = 7;
            this.exitButton.Text = "Ext";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // Form1
            // 
            this.AcceptButton = this.calculateButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 337);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.calculateButton);
            this.Controls.Add(this.labelTime);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox);
            this.Controls.Add(this.textDistance);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.groupBox.ResumeLayout(false);
            this.groupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textDistance;
        private System.Windows.Forms.GroupBox groupBox;
        private System.Windows.Forms.RadioButton radSteel;
        private System.Windows.Forms.RadioButton radWater;
        private System.Windows.Forms.RadioButton radAir;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelTime;
        private System.Windows.Forms.Button calculateButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Button exitButton;
    }
}

