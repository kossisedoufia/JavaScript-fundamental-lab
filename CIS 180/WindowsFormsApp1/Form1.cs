using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

            try
            {
                double mass = double.Parse(txtMass.Text);

                double weight = mass * 9.8;
                lblResultat.Text = $"weight={weight:F2} newtons";
                if (weight > 1000)
                {
                    MessageBox.Show("the object is too heavy.", "Resultat");
                }
                else if (weight < 10)
                { 
                    MessageBox.Show("the object is too light.", "Resultat");
                }
                { 
    }       }
            catch (FormatException)
            {
         
                 MessageBox.Show("please enter a valid numeric mass", "input error");

            }
        }
    }
}
