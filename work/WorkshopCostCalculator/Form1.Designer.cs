namespace WorkshopCostCalculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox lstWorkshop;
        private System.Windows.Forms.RadioButton rdoAustin;
        private System.Windows.Forms.RadioButton rdoChicago;
        private System.Windows.Forms.RadioButton rdoDallas;
        private System.Windows.Forms.RadioButton rdoOrlando;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox txtTotalCost;
        private System.Windows.Forms.Label lblCost;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lstWorkshop = new System.Windows.Forms.ListBox();
            this.rdoAustin = new System.Windows.Forms.RadioButton();
            this.rdoChicago = new System.Windows.Forms.RadioButton();
            this.rdoDallas = new System.Windows.Forms.RadioButton();
            this.rdoOrlando = new System.Windows.Forms.RadioButton();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtTotalCost = new System.Windows.Forms.TextBox();
            this.lblCost = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lstWorkshop
            this.lstWorkshop.FormattingEnabled = true;
            this.lstWorkshop.Items.AddRange(new object[] {
            "Handling Stress",
            "Time Management",
            "Supervision Skills",
            "Negotiation",
            "How to Interview"});
            this.lstWorkshop.Location = new System.Drawing.Point(30, 30);
            this.lstWorkshop.Size = new System.Drawing.Size(200, 95);

            // Radio buttons
            this.rdoAustin.Location = new System.Drawing.Point(260, 30);
            this.rdoAustin.Text = "Austin";
            this.rdoChicago.Location = new System.Drawing.Point(260, 55);
            this.rdoChicago.Text = "Chicago";
            this.rdoDallas.Location = new System.Drawing.Point(260, 80);
            this.rdoDallas.Text = "Dallas";
            this.rdoOrlando.Location = new System.Drawing.Point(260, 105);
            this.rdoOrlando.Text = "Orlando";

            // Buttons
            this.btnCalculate.Text = "Calculate Cost";
            this.btnCalculate.Location = new System.Drawing.Point(30, 150);
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            this.btnClear.Text = "Clear";
            this.btnClear.Location = new System.Drawing.Point(150, 150);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // Cost label & textbox
            this.lblCost.Text = "Cost of Workshop:";
            this.lblCost.Location = new System.Drawing.Point(30, 190);
            this.txtTotalCost.Location = new System.Drawing.Point(150, 190);
            this.txtTotalCost.ReadOnly = true;

            // Form1
            this.ClientSize = new System.Drawing.Size(400, 250);
            this.Controls.Add(this.lstWorkshop);
            this.Controls.Add(this.rdoAustin);
            this.Controls.Add(this.rdoChicago);
            this.Controls.Add(this.rdoDallas);
            this.Controls.Add(this.rdoOrlando);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblCost);
            this.Controls.Add(this.txtTotalCost);
            this.Text = "Workshop Cost Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
