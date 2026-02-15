using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank__Charges
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)

        { 
            // Constants
            const decimal BASE_FEE = 10.00m;

            // Variables
            int numberOfChecks;
            decimal checkFeeRate = 0.00m;
            decimal totalFees;

            // 1. Input Handling and Validation (Try-Catch for non-numeric input)
            try
            {
                // Attempt to read and convert the input text to an integer
                numberOfChecks = int.Parse(txtNumberOfChecks.Text);
            }
            catch
            {
                // Handle missing or non-numeric input
                MessageBox.Show("Please enter a valid, numeric value for the number of checks.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtbox.Text = ""; // Clear the result field
                txtNumberOfChecks.Focus();
                return; // Stop the function execution
            }

            // 2. Range Validation (Negative or Over 1000)
            if (numberOfChecks < 0 || numberOfChecks > 1000)
            {
                MessageBox.Show("Number of checks must be between 0 and 1000", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtbox.Text = ""; // Do not display a total fee
                txtNumberOfChecks.Focus();
                return; // Stop the function execution
            }

            // 3. Determine the Check Fee Rate
            if (numberOfChecks < 20)
            {
                checkFeeRate = 0.10m;
            }
            else if (numberOfChecks <= 39) // 20 to 39 checks
            {
                checkFeeRate = 0.08m;
            }
            else if (numberOfChecks <= 59) // 40 to 59 checks
            {
                checkFeeRate = 0.06m;
            }
            else // 60 or more checks
            {
                checkFeeRate = 0.04m;
            }

            // 4. Calculate Total Fees
            totalFees = BASE_FEE + (numberOfChecks * checkFeeRate);

            // 5. Display the result, formatted as currency
            txtbox.Text = totalFees.ToString("C2"); // "C2" formats as currency with 2 decimal places
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNumberOfChecks.Text = ""; // Clear the input field
            txtbox.Text = "";      // Clear the output field
            txtNumberOfChecks.Focus();   // Set focus back to the input

        }

        private void btnExit_Click(object sender, EventArgs e)
        {

            this.Close();
        }
    }}

    
    
    

