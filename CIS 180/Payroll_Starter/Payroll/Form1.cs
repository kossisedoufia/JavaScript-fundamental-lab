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
          
        }

        private void addMovieButton_Click(object sender, EventArgs e)
        {
            // 1. Employee Name Input Validation
            string name = nameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Employee Name is required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameTextBox.Focus();
                
            }

            // 2. Hours Worked Input Validation and Conversion
            if (string.IsNullOrEmpty(baseTextBox.Text))
            {
                MessageBox.Show("Hours worked is required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                baseTextBox.Focus();
                
            }

            double hoursWorked;
            // Use try-catch to handle non-numeric exceptions (as required by the prompt)
            try
            {
                hoursWorked = Convert.ToDouble(baseTextBox.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input. Hours worked must be a non-numeric error.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                baseTextBox.Focus();
                
            }
            catch (OverflowException)
            {
                MessageBox.Show("The hours worked value is too large.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                baseTextBox.Focus();
                return;
            }

            // 3. Pay Calculation Logic
            double baseHours = Math.Min(baseListBox, BASE_HOURS_LIMIT);
            double otHours = Math.Max(0, baseListBox- BASE_HOURS_LIMIT);

            double basePay = baseHours * BASE_RATE;
            double otPay = otHours * OT_RATE;

            // 4. Store Data (for Total Payroll calculation)
            nameTextBox.Add(name);
            baseCheckBox.Add(basePay);
            overCheckBox.Add(otPay);

            // 5. Update ListBoxes
            // Ensure you have ListBox controls named 'lstNames' and 'lstPayDetails'
            nameListBox.Items.Add(name);

            // Format: "Hours Worked (HH.MM) | Base Pay ($$$$.$$) | OT Pay ($$$$.$$)"
            string payDetails = $"{baseListBox.ToString("N2")} hrs | Base: {basePay.ToString("C2")} | OT: {otPay.ToString("C2")}";
            lstPayDetails.Items.Add(payDetails);

            // 6. Clear input fields for the next employee
            txtName.Clear();
            txtHoursWorked.Clear();
            txtName.Focus();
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
