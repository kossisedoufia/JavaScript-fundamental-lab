using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Movie_Cost_calculator
{
    public partial class Form1 : Form
    {
        // constant Tax
        const double TAX = 0.07;
        public Form1()
        {
            InitializeComponent();
        }

        // My Name Yao Benoit Makouhoui
        private void calculateButton_Click(object sender, EventArgs e)
        {
            try
            {
                double ticket; // to display nomber of ticket
                int popcorn;  // to display nomber of popcorn
                int drink;   // to display nomber of drink
                double tax; // the amount of the tax
                double total; // the amount of total

                ticket = double.Parse(ticketTextBox.Text);
                popcorn = int.Parse(popcornTextBox.Text);
                drink = int.Parse(drinkTextBox.Text);
                tax = (ticket + popcorn + drink) * TAX; // calculate resultat of tax
                total = ticket + popcorn + drink + tax;  // calculate resultat of total

                resultatTaxLabel.Text = tax.ToString("C"); // display resultat Tax
                resultatTotalLabel.Text = total.ToString("C"); // display resultat Total
                ticketTextBox.Focus();
            }
            catch
            {
                //Display the message error.
                MessageBox.Show("error message");
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            // Clear all inputs and output
            ticketTextBox.Text = "";
            popcornTextBox.Text = "";
            drinkTextBox.Text = "";
            resultatTaxLabel.Text = "";
            resultatTotalLabel.Text = "";
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the application
            this.Close();
        }

    }
}
