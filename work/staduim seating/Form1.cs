using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace staduim_seating
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        // my name :kossi sedoufia
        private void button1_Click(object sender, EventArgs e)
        {
            // constant value of class A, B,C
            const double PRICE_A = 15;
            const double PRICE_B = 12;
            const double PRICE_C = 9;


            int ticketsA, ticketsB, ticketsC; //number of A tickets
            Double revenueA, revenueB, revenueC; // revenue of class A

            try
            {

                ticketsA = int.Parse(classATextBox.Text);
                revenueA = ticketsA * PRICE_A;
                revenueLabelA.Text = revenueA.ToString("c");
                classATextBox.Focus();
            }
            catch
            {
                MessageBox.Show("error.try again");
                revenueA = 0;
            }




            try
            {
                ticketsB = int.Parse(classBTextBox.Text);
                revenueB = ticketsB * PRICE_B;
                revenueLabelB.Text = revenueB.ToString("c");
                classBTextBox.Focus();


            }
            catch
            {
                MessageBox.Show("error.try agaain");
                revenueB = 0;
            }



            try
            {
                ticketsC = int.Parse(classCTextBox.Text);
                revenueC = ticketsC * PRICE_C;
                revenueLabelC.Text = revenueC.ToString("C");
                classCTextBox.Focus();


            }
            catch

            {
                MessageBox.Show("error try again");
                revenueC = 0;
            }
             
                // total (A + B +C)
                double totalRevenue = revenueA + revenueB + revenueC ;
                 totalRevenueLabel.Text = totalRevenue.ToString("C");







        }       
           

            
            
            
               
        
          
           
            
             
     
           
      
            
       

        private void button2_Click(object sender, EventArgs e)
        {
            classATextBox.Text = "" ;
            classBTextBox.Text = "" ;
            classCTextBox.Text = "" ;
            revenueLabelA.Text= "" ;
            revenueLabelB.Text = "" ;
            revenueLabelC.Text = "" ;
            totalRevenueLabel.Text = "";
         
          
      
           

          
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
