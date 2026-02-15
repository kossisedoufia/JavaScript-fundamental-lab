namespace Workshop_Cost_Calculator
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
            this.listWorkshop = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.radioAustin = new System.Windows.Forms.RadioButton();
            this.radioChicago = new System.Windows.Forms.RadioButton();
            this.radioDallas = new System.Windows.Forms.RadioButton();
            this.radioOrlando = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonCalculate = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.textTotalCost = new System.Windows.Forms.TextBox();
            this.buttonClear = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listWorkshop
            // 
            this.listWorkshop.FormattingEnabled = true;
            this.listWorkshop.ItemHeight = 16;
            this.listWorkshop.Items.AddRange(new object[] {
            "Handling Stress",
            "Time Management",
            "Supervision Skills",
            "Negotiation",
            "How to Interview"});
            this.listWorkshop.Location = new System.Drawing.Point(25, 84);
            this.listWorkshop.Name = "listWorkshop";
            this.listWorkshop.Size = new System.Drawing.Size(165, 100);
            this.listWorkshop.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Pick a Workshop";
            // 
            // radioAustin
            // 
            this.radioAustin.AutoSize = true;
            this.radioAustin.Location = new System.Drawing.Point(232, 84);
            this.radioAustin.Name = "radioAustin";
            this.radioAustin.Size = new System.Drawing.Size(64, 20);
            this.radioAustin.TabIndex = 2;
            this.radioAustin.TabStop = true;
            this.radioAustin.Text = "Austin";
            this.radioAustin.UseVisualStyleBackColor = true;
            // 
            // radioChicago
            // 
            this.radioChicago.AutoSize = true;
            this.radioChicago.Location = new System.Drawing.Point(232, 110);
            this.radioChicago.Name = "radioChicago";
            this.radioChicago.Size = new System.Drawing.Size(78, 20);
            this.radioChicago.TabIndex = 3;
            this.radioChicago.TabStop = true;
            this.radioChicago.Text = "Chicago";
            this.radioChicago.UseVisualStyleBackColor = true;
            // 
            // radioDallas
            // 
            this.radioDallas.AutoSize = true;
            this.radioDallas.Location = new System.Drawing.Point(232, 136);
            this.radioDallas.Name = "radioDallas";
            this.radioDallas.Size = new System.Drawing.Size(67, 20);
            this.radioDallas.TabIndex = 4;
            this.radioDallas.TabStop = true;
            this.radioDallas.Text = "Dallas";
            this.radioDallas.UseVisualStyleBackColor = true;
            // 
            // radioOrlando
            // 
            this.radioOrlando.AutoSize = true;
            this.radioOrlando.Location = new System.Drawing.Point(232, 162);
            this.radioOrlando.Name = "radioOrlando";
            this.radioOrlando.Size = new System.Drawing.Size(76, 20);
            this.radioOrlando.TabIndex = 5;
            this.radioOrlando.TabStop = true;
            this.radioOrlando.Text = "Orlando";
            this.radioOrlando.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(229, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Cost and Location";
            // 
            // buttonCalculate
            // 
            this.buttonCalculate.Location = new System.Drawing.Point(135, 211);
            this.buttonCalculate.Name = "buttonCalculate";
            this.buttonCalculate.Size = new System.Drawing.Size(149, 36);
            this.buttonCalculate.TabIndex = 7;
            this.buttonCalculate.Text = "Calculate Cost";
            this.buttonCalculate.UseVisualStyleBackColor = true;
            this.buttonCalculate.Click += new System.EventHandler(this.buttonCalculate_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(69, 279);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Cost of Work Shop:";
            // 
            // textTotalCost
            // 
            this.textTotalCost.Location = new System.Drawing.Point(196, 279);
            this.textTotalCost.Name = "textTotalCost";
            this.textTotalCost.Size = new System.Drawing.Size(147, 22);
            this.textTotalCost.TabIndex = 9;
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(150, 323);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(149, 44);
            this.buttonClear.TabIndex = 10;
            this.buttonClear.Text = "Clear";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(418, 398);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.textTotalCost);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonCalculate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.radioOrlando);
            this.Controls.Add(this.radioDallas);
            this.Controls.Add(this.radioChicago);
            this.Controls.Add(this.radioAustin);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listWorkshop);
            this.Name = "Form1";
            this.Text = "Workshop Cost Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listWorkshop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton radioAustin;
        private System.Windows.Forms.RadioButton radioChicago;
        private System.Windows.Forms.RadioButton radioDallas;
        private System.Windows.Forms.RadioButton radioOrlando;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonCalculate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textTotalCost;
        private System.Windows.Forms.Button buttonClear;
    }
}

