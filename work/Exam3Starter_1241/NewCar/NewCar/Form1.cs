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
        {
            try
            {
                // Variables locales
                decimal basePrice, options = 5000m, taxRate = 0m, taxAmount, totalPrice;

                // Validation du prix
                if (!decimal.TryParse(baseTextBox.Text, out basePrice))
                {
                    MessageBox.Show("Veuillez entrer un prix de base valide.", "Erreur");
                    baseTextBox.Focus();

                }

                if (basePrice <= 0 || basePrice > 50000)
                {
                    MessageBox.Show("Le prix de base doit être entre 0 et 50 000.", "Erreur");
                    baseTextBox.Focus();

                }

                // Déterminer le taux de taxe selon l’état
                if (illinoisRadioButton.Checked)
                {
                    taxRate = 0.0625m;

                }
                else if (missouriRadioButton.Checked)
                {

                    taxRate = 0.0425m;

                }
                else
                { 
                taxRate = 0.05m;

                }
                // Calcul taxe et total (les 5000 $ sont toujours ajoutés)
                decimal taxableAmount = basePrice + options;
                taxAmount = taxableAmount * taxRate;
                totalPrice = taxableAmount + taxAmount;

                // Affichage format monétaire
                taxLabel.Text = taxAmount.ToString("C");
                totalLabel.Text = totalPrice.ToString("C");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " );
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            {
                baseTextBox.Text= "" ;
                otherRadioButton.Text = "";
                illinoisRadioButton.Text= "";
                taxLabel.Text = "";
                totalLabel.Text = "";
                baseTextBox.Focus();
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            {
                this.Close();
            }
        }
    }
}
