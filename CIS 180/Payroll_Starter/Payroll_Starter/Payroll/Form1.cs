using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DynamicMovies
{
    public partial class Form1 : Form
    { //kossi sedoufia
 
        // Constants
        const double BASE_RATE = 15.00;
        const double OVERTIME_RATE = 22.50;
        public Form1()
        {
            InitializeComponent();
        }

        private void totalButton_Click(object sender, EventArgs e)
        {
            outputLabel.Items.Clear();

            if (!baseCheckBox.Checked && !overCheckBox.Checked)
            {
                MessageBox.Show("Please select at least one payroll type.");
               
            }

            double grandTotal = 0;

            for (int i = 0; i < nameListBox.Items.Count; i++)
            {
                string employee = nameListBox.Items[i].ToString();
                int baseHours = int.Parse(baseListBox.Items[i].ToString());
                int otHours = int.Parse(overListBox.Items[i].ToString());

                double total = 0;

                // Base only
                if (baseCheckBox.Checked && !overCheckBox.Checked)
                {
                    total = baseHours * BASE_RATE;
                   outputLabel.Items.Add($"{employee}: Base Pay = ${total:F2}");
                }
                // OT only
                else if (!baseCheckBox.Checked && overCheckBox.Checked)
                {
                    total = otHours * OVERTIME_RATE;
                    outputLabel.Items.Add($"{employee}: OT Pay = ${total:F2}");
                }
                // Both
                else
                {
                    double basePay = baseHours * BASE_RATE;
                    double otPay = otHours * OVERTIME_RATE;
                    total = basePay + otPay;
                    outputLabel.Items.Add($"{employee}: Base + OT = ${total:F2}");
                }

                grandTotal += total;
            }

            outputLabel.Items.Clear();
            outputLabel.Items.Add($"TOtal base and overtime PAYROLL is = ${grandTotal:F2}");

        }

        private void addMovieButton_Click(object sender, EventArgs e)
        {
            string name = nameTextBox.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("Please enter a name.");

            }

            if (!int.TryParse(baseListBox.Text, out int hours) || hours < 0)
            {
                MessageBox.Show("Please enter valid positive hours.");

            }

            if (!int.TryParse(overListBox.Text, out int overtime) || overtime < 0)
            {
                MessageBox.Show("Please enter valid positive overtime hours.");

            }
            }

        private void clearButton_Click(object sender, EventArgs e)
        {
            nameTextBox.Text = "";
            nameListBox.Text="";
            baseListBox.Text="";
            overListBox.Text="";
            baseTextBox.Text = "";

            nameTextBox.Focus();

        }
    }
}
