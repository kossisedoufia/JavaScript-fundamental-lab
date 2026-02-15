namespace Movie_Cost_calculator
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
            this.ticketsLabel = new System.Windows.Forms.Label();
            this.popcornsLabel = new System.Windows.Forms.Label();
            this.drinksLabel = new System.Windows.Forms.Label();
            this.taxLabel = new System.Windows.Forms.Label();
            this.totalLabel = new System.Windows.Forms.Label();
            this.ticketTextBox = new System.Windows.Forms.TextBox();
            this.popcornTextBox = new System.Windows.Forms.TextBox();
            this.drinkTextBox = new System.Windows.Forms.TextBox();
            this.resultatTaxLabel = new System.Windows.Forms.Label();
            this.resultatTotalLabel = new System.Windows.Forms.Label();
            this.calculateButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(115, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(333, 53);
            this.label1.TabIndex = 0;
            this.label1.Text = "Movie Cost Calculator";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ticketsLabel
            // 
            this.ticketsLabel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ticketsLabel.Location = new System.Drawing.Point(168, 123);
            this.ticketsLabel.Name = "ticketsLabel";
            this.ticketsLabel.Size = new System.Drawing.Size(85, 34);
            this.ticketsLabel.TabIndex = 1;
            this.ticketsLabel.Text = "Ticket";
            this.ticketsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // popcornsLabel
            // 
            this.popcornsLabel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.popcornsLabel.Location = new System.Drawing.Point(168, 166);
            this.popcornsLabel.Name = "popcornsLabel";
            this.popcornsLabel.Size = new System.Drawing.Size(85, 34);
            this.popcornsLabel.TabIndex = 2;
            this.popcornsLabel.Text = "Popcorn";
            this.popcornsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // drinksLabel
            // 
            this.drinksLabel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.drinksLabel.Location = new System.Drawing.Point(168, 209);
            this.drinksLabel.Name = "drinksLabel";
            this.drinksLabel.Size = new System.Drawing.Size(85, 34);
            this.drinksLabel.TabIndex = 3;
            this.drinksLabel.Text = "Drink";
            this.drinksLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // taxLabel
            // 
            this.taxLabel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.taxLabel.Location = new System.Drawing.Point(168, 267);
            this.taxLabel.Name = "taxLabel";
            this.taxLabel.Size = new System.Drawing.Size(85, 34);
            this.taxLabel.TabIndex = 4;
            this.taxLabel.Text = "Tax";
            this.taxLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // totalLabel
            // 
            this.totalLabel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalLabel.Location = new System.Drawing.Point(168, 301);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(85, 34);
            this.totalLabel.TabIndex = 5;
            this.totalLabel.Text = "Total";
            this.totalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ticketTextBox
            // 
            this.ticketTextBox.Location = new System.Drawing.Point(276, 132);
            this.ticketTextBox.Name = "ticketTextBox";
            this.ticketTextBox.Size = new System.Drawing.Size(136, 22);
            this.ticketTextBox.TabIndex = 0;
            this.ticketTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // popcornTextBox
            // 
            this.popcornTextBox.Location = new System.Drawing.Point(276, 175);
            this.popcornTextBox.Name = "popcornTextBox";
            this.popcornTextBox.Size = new System.Drawing.Size(136, 22);
            this.popcornTextBox.TabIndex = 1;
            this.popcornTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // drinkTextBox
            // 
            this.drinkTextBox.Location = new System.Drawing.Point(276, 218);
            this.drinkTextBox.Name = "drinkTextBox";
            this.drinkTextBox.Size = new System.Drawing.Size(136, 22);
            this.drinkTextBox.TabIndex = 2;
            this.drinkTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // resultatTaxLabel
            // 
            this.resultatTaxLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.resultatTaxLabel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resultatTaxLabel.Location = new System.Drawing.Point(276, 267);
            this.resultatTaxLabel.Name = "resultatTaxLabel";
            this.resultatTaxLabel.Size = new System.Drawing.Size(135, 34);
            this.resultatTaxLabel.TabIndex = 4;
            this.resultatTaxLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // resultatTotalLabel
            // 
            this.resultatTotalLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.resultatTotalLabel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resultatTotalLabel.Location = new System.Drawing.Point(276, 301);
            this.resultatTotalLabel.Name = "resultatTotalLabel";
            this.resultatTotalLabel.Size = new System.Drawing.Size(135, 34);
            this.resultatTotalLabel.TabIndex = 5;
            this.resultatTotalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // calculateButton
            // 
            this.calculateButton.Location = new System.Drawing.Point(95, 370);
            this.calculateButton.Name = "calculateButton";
            this.calculateButton.Size = new System.Drawing.Size(105, 30);
            this.calculateButton.TabIndex = 3;
            this.calculateButton.Text = "Calculate";
            this.calculateButton.UseVisualStyleBackColor = true;
            this.calculateButton.Click += new System.EventHandler(this.calculateButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.Location = new System.Drawing.Point(246, 370);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(105, 30);
            this.clearButton.TabIndex = 6;
            this.clearButton.Text = "Clear";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(390, 370);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(105, 30);
            this.exitButton.TabIndex = 7;
            this.exitButton.Text = "Exit";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // Form1
            // 
            this.AcceptButton = this.calculateButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleTurquoise;
            this.ClientSize = new System.Drawing.Size(562, 450);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.calculateButton);
            this.Controls.Add(this.resultatTotalLabel);
            this.Controls.Add(this.resultatTaxLabel);
            this.Controls.Add(this.drinkTextBox);
            this.Controls.Add(this.popcornTextBox);
            this.Controls.Add(this.ticketTextBox);
            this.Controls.Add(this.totalLabel);
            this.Controls.Add(this.taxLabel);
            this.Controls.Add(this.drinksLabel);
            this.Controls.Add(this.popcornsLabel);
            this.Controls.Add(this.ticketsLabel);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Movie cost Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label ticketsLabel;
        private System.Windows.Forms.Label popcornsLabel;
        private System.Windows.Forms.Label drinksLabel;
        private System.Windows.Forms.Label taxLabel;
        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.TextBox ticketTextBox;
        private System.Windows.Forms.TextBox popcornTextBox;
        private System.Windows.Forms.TextBox drinkTextBox;
        private System.Windows.Forms.Label resultatTaxLabel;
        private System.Windows.Forms.Label resultatTotalLabel;
        private System.Windows.Forms.Button calculateButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Button exitButton;
    }
}

