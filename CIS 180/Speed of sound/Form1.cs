using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Speed_of_sound
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btncalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double distance = double.Parse(txtDistance.Text);

                if (distance < 0)
                {
                    MessageBox.Show("Distance cannot be negative.");
                    return;
                }

                double speed = 0;

                if (radAir.Checked)
                    speed = 1100;
                else if (radWater.Checked)
                    speed = 4900;
                else if (radSteel.Checked)
                    speed = 16400;
                else
                {
                    MessageBox.Show("Please select a medium.");
                    return;
                }

                double time = distance / speed;
                lblTime.Text = time.ToString("n2");
            }
            catch
            {
                MessageBox.Show("Please enter a valid numeric distance.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDistance.Clear();
            lblTime.Text = "";
            radAir.Text = "";
            radWater.Text = "";
            radSteel.Text = "";
            txtDistance.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
        