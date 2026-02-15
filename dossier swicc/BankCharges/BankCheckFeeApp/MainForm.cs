using System;
using System.Globalization;
using System.Windows.Forms;

namespace BankCheckFeeApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtChecks.Text = string.Empty;
            lblResultTitle.Text = string.Empty;
            lblResult.Text = string.Empty;
            txtChecks.Focus();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            lblResultTitle.Text = string.Empty;
            lblResult.Text = string.Empty;

            string input = txtChecks.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                lblResultTitle.Text = "Error:";
                lblResult.Text = "Please enter the number of checks.";
                return;
            }

            if (!int.TryParse(input, out int checks))
            {
                lblResultTitle.Text = "Error:";
                lblResult.Text = "Please enter a numeric whole number for checks.";
                return;
            }

            if (checks < 0 || checks > 1000)
            {
                lblResultTitle.Text = "Error:";
                lblResult.Text = "Number of checks must be between 0 and 1000";
                return;
            }

            decimal rate = GetRate(checks);
            decimal totalFee = 10.00m + checks * rate;

            lblResultTitle.Text = $"Number of Checks: {checks}";
            lblResult.Text = $"Total Fees: {totalFee.ToString("C2", CultureInfo.CurrentCulture)}";
        }

        private decimal GetRate(int checks)
        {
            if (checks < 20) return 0.10m;
            if (checks <= 39) return 0.08m;
            if (checks <= 59) return 0.06m;
            return 0.04m;
        }
    }
}
