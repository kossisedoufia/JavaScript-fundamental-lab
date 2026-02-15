using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Book_Sales_Calculator
{
    public partial class Form1 : Form
    {
        // THIS IS THE LINE YOU ARE LIKELY MISSING:
        private List<decimal> bookPrices = new List<decimal>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Variables to hold input
            string title = txtTitle.Text;
            string priceText = txtPrice.Text;
            decimal price;

            // --- Validation Block ---

            // Check if Title is missing
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Enter a title");
                txtTitle.Focus();
                // Stop execution
            }

            // Check if Price is numeric
            if (decimal.TryParse(priceText, out price))
            {
                MessageBox.Show("Please enter a valid numeric price.");
                txtPrice.Focus();
                txtPrice.SelectAll();
               
            }

            // Check if Price is negative
            if (price < 0)
            {
                MessageBox.Show("Enter a positive price");
                txtPrice.Focus();
                txtPrice.SelectAll();
              
            }

            // 1. Add the valid price to our hidden logic list
            bookPrices.Add(price);

            // 2. Add Title to the LEFT ListBox
            lstPrices.Items.Add(title);

            // 3. Add Price to the RIGHT ListBox (formatted as currency)
            lstPrices.Items.Add(price.ToString("c"));

            // Clear input controls
            txtTitle.Clear();
            txtPrice.Clear();

            // Return focus to the text box for the next entry
            txtTitle.Focus();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal subtotal = 0m;
            decimal taxAmount = 0m;
            decimal totalSale = 0m;
            const decimal TAX_RATE = 0.07m; // 7% Tax Rate

            // REQUIREMENT: Use a counter-controlled loop (for loop)
            // We iterate through the hidden 'bookPrices' list
            for (int i = 0; i < bookPrices.Count; i++)
            {
                subtotal += bookPrices[i];
            }

            // Calculate Tax and Total
            taxAmount = subtotal * TAX_RATE;
            totalSale = subtotal + taxAmount;

            // Display results formatted as Currency ("c")
            lblTaxOutput.Text = taxAmount.ToString("c");
            lblTotalOutput.Text = totalSale.ToString("c");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Empty all input and output controls
            txtTitle.Text="";
            txtPrice.Text="";
            lblTaxOutput.Text = "";
            lblTotalOutput.Text = "";

            // Clear BOTH ListBoxes
            lstTitles.Items.Clear();
            lstPrices.Items.Clear();

            // Clear the hidden logic list
            bookPrices.Clear();

            // Reset focus to the start
            txtTitle.Focus();
        }
    }
}
