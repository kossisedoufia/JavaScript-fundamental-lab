using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Distance_Calculator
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
                // Read inputs
                double speed = double.Parse(textSpeed.Text);
                int hours = int.Parse(textHours.Text);

                // Validate positive numbers
                if (speed <= 0 || hours <= 0)
                {
                    MessageBox.Show("Please enter positive values only.");
                    textSpeed.Focus();
                    
                }

                // Counter-controlled while loop
                int counter = 1;
                while (counter <= hours)
                {
                    double distance = speed * counter;
                    listOutput.Items.Add("After hour " + counter +" the distance is "+ distance);
                    counter++;
                }
            }
            catch
            {
                MessageBox.Show("Invalid input. Please enter numbers only.");
                textSpeed.Focus();
            }
        }

        private void exiteButton_Click(object sender, EventArgs e)
        {
          this.  Close();
        }
    }
}
