using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Workshop_Cost_Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            string workshop = "";
            int days = 0;
            double registrationFee = 0;
            double lodgingPerDay = 0;

            // --------------------------
            // 1. Get selected workshop
            // --------------------------
            if (listWorkshop.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a workshop.");
                return;
            }

            workshop = listWorkshop.SelectedItem.ToString();

            // Use a WHILE loop to find the workshop information
            bool found = false;

            string[] names = { "Handling Stress", "Time Management", "Supervision Skills", "Negotiation", "How to Interview" };
            int[] wdays = { 3, 3, 3, 5, 1 };
            double[] fees = { 595, 695, 995, 1295, 395 };

            int i = 0;
            while (i < names.Length && !found)
            {
                if (workshop == names[i])
                {
                    days = wdays[i];
                    registrationFee = fees[i];
                    found = true;
                }
                i++;
            }

            // --------------------------
            // 2. Get selected location
            // --------------------------
            if (radioAustin.Checked) lodgingPerDay = 95;
            else if (radioChicago.Checked) lodgingPerDay = 125;
            else if (radioDallas.Checked) lodgingPerDay = 110;
            else if (radioOrlando.Checked) lodgingPerDay = 100;
            else
            {
                MessageBox.Show("Please select a location.");
                return;
            }

            // --------------------------
            // 3. Calculate lodging cost using WHILE
            // --------------------------
            double lodgingCost = 0;

            int counter = 0;
            while (counter < days)
            {
                lodgingCost += lodgingPerDay;
                counter++;
            }

            // --------------------------
            // 4. Total cost
            // --------------------------
            double total = registrationFee + lodgingCost;

            // --------------------------
            // 5. Display result
            // --------------------------
            textTotalCost.Text = total.ToString("c");
        }
        private void buttonClear_Click(object sender, EventArgs e)
        {
            listWorkshop.ClearSelected();
            radioAustin.Text = "";
            radioChicago.Text= "";
            radioDallas.Text = "";
            radioOrlando.Text= "";
            textTotalCost.Clear();
        }
    }
}
