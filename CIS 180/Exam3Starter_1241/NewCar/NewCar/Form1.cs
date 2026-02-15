using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NewCar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        { }
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // A. DECLARATIONS AND CONSTANTS
            const decimal OPTIONS_PACKAGE_PRICE = 5000.00m;
            const decimal IL_RATE = 0.0625m; // 6.25%
            const decimal MO_RATE = 0.0425m; // 4.25%
            const decimal OTHER_RATE = 0.05m; // 5.00%

            decimal basePrice = 0.00m;
            decimal subTotalBeforeTax = 0.00m; // Amount on which tax is calculated
            decimal taxRate = 0.00m;
            decimal tax = 0.00m;
            decimal totalPrice = 0.00m;

            // 1. INPUT HANDLING & EXCEPTION GUARD (Try-Catch)
            try
            {
                basePrice = decimal.Parse(baseTextBox.Text);
            }
            catch (FormatException)
            {
                // Handle non-numeric input
                MessageBox.Show("Please enter a valid number for the Base Price.", "Input Error");
                baseTextBox.Focus();
                return;
            }
            catch (Exception ex)
            {
                // Handle any other unexpected exception
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error");
                return;
            }

            // 2. BASE PRICE RANGE VALIDATION (0 to 50000)
            if (basePrice <= 0 || basePrice > 50000)
            {
                // Do not attempt to calculate/display tax or total when base price is outside the acceptable range.
                MessageBox.Show("Base Price must be between $0.01 and $50,000.00.", "Validation Error");
                baseTextBox.Focus(); // Set focus back as required
                return;
            }

            // 3. DETERMINE TAXABLE SUBTOTAL
            // Start with the base price
            subTotalBeforeTax = basePrice;

            // If Options Package is checked, add $5000 to the taxable amount
            if (optionsCheckBox.Checked)
            {
                subTotalBeforeTax += OPTIONS_PACKAGE_PRICE;
            }

            // 4. DETERMINE TAX RATE
            if (illinoisRadioButton.Checked)
            {
                taxRate = IL_RATE;
            }
            else if (missouriRadioButton.Checked)
            {
                taxRate = MO_RATE;
            }
            else // Assumes radOther is checked if neither IL nor MO are
            {
                taxRate = OTHER_RATE;
            }

            // 5. CALCULATE TAX AND TOTAL PRICE
            tax = subTotalBeforeTax * taxRate;

            // Total Price is the sum of Base Price, Options Package (if applicable), and Tax.
            // subTotalBeforeTax already contains (Base Price + Options Package), so we use it.
            totalPrice = subTotalBeforeTax + tax;

            // 6. DISPLAY RESULTS AND FORMAT (Currency format)
            taxLabel.Text = tax.ToString("C"); // "C" provides currency formatting (e.g., $3,437.50)
            totalLabel.Text = totalPrice.ToString("C");

            // 7. FOCUS CONTROL
            // Set focus back to the input control after a valid calculation.
            baseTextBox.Focus();

        }
    }
}  