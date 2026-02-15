using System;
using System.Windows.Forms;

namespace WorkshopCostCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double registrationFee = 0;
            int days = 0;
            double lodgingPerDay = 0;

            if (lstWorkshop.SelectedItem == null)
            {
                MessageBox.Show("Please select a workshop.");
                return;
            }

            string workshop = lstWorkshop.SelectedItem.ToString();

            switch (workshop)
            {
                case "Handling Stress":
                    days = 3; registrationFee = 595; break;
                case "Time Management":
                    days = 3; registrationFee = 695; break;
                case "Supervision Skills":
                    days = 3; registrationFee = 995; break;
                case "Negotiation":
                    days = 5; registrationFee = 1295; break;
                case "How to Interview":
                    days = 1; registrationFee = 395; break;
            }

            if (rdoAustin.Checked) lodgingPerDay = 95;
            else if (rdoChicago.Checked) lodgingPerDay = 125;
            else if (rdoDallas.Checked) lodgingPerDay = 110;
            else if (rdoOrlando.Checked) lodgingPerDay = 100;
            else
            {
                MessageBox.Show("Please select a location.");
                return;
            }

            double totalCost = registrationFee + (days * lodgingPerDay);
            txtTotalCost.Text = totalCost.ToString("C");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstWorkshop.ClearSelected();
            rdoAustin.Checked = false;
            rdoChicago.Checked = false;
            rdoDallas.Checked = false;
            rdoOrlando.Checked = false;
            txtTotalCost.Clear();
        }
    }
}
