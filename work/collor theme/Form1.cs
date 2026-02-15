using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace collor_theme
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void yellowButton_CheckedChanged(object sender, EventArgs e)
        {
            if (yellowButton.Checked)
            {
                this.BackColor = Color.Yellow;
            }
        }

        private void redButton_CheckedChanged(object sender, EventArgs e)
        {
            if (redButton.Checked) 
                { this.BackColor = Color.Red; }
        }

        private void whiteButton_CheckedChanged(object sender, EventArgs e)
        {
            if (whiteButton.Checked) 
                { this.BackColor = Color.White; }
        }

        private void backButton_CheckedChanged(object sender, EventArgs e)
        {
            if (!backButton.Checked)
            {this.BackColor = SystemColors.Control;}
            
             
            
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // close the form. 
            this.Close();
        }
    }
}
