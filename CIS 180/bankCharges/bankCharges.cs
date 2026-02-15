// File: Program.cs
using System;
using System.Windows.Forms;

namespace BankCheckFeeApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}


// File: MainForm.cs
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace BankCheckFeeApp
{
    public class MainForm : Form
    {
        private TextBox txtChecks;
        private Label lblNumberPrompt;
        private Label lblResultTitle;
        private Label lblResult;
        private Button btnCalculate;
        private Button btnClear;
        private GroupBox grpOutput;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Form
            this.Text = "Bank Service Fee Calculator";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(420, 220);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Prompt label
            lblNumberPrompt = new Label();
            lblNumberPrompt.Text = "Number of Checks:";
            lblNumberPrompt.Location = new Point(20, 22);
            lblNumberPrompt.AutoSize = true;
            this.Controls.Add(lblNumberPrompt);

            // TextBox for input
            txtChecks = new TextBox();
            txtChecks.Location = new Point(150, 18);
            txtChecks.Width = 200;
            txtChecks.TabIndex = 0;
            this.Controls.Add(txtChecks);

            // Calculate button
            btnCalculate = new Button();
            btnCalculate.Text = "Calculate";
            btnCalculate.Size = new Size(120, 30);
            btnCalculate.Location = new Point(50, 60);
            btnCalculate.Click += BtnCalculate_Click;
            btnCalculate.TabIndex = 1;
            this.Controls.Add(btnCalculate);

            // Clear button
            btnClear = new Button();
            btnClear.Text = "Clear";
            btnClear.Size = new Size(120, 30);
            btnClear.Location = new Point(200, 60);
            btnClear.Click += BtnClear_Click;
            btnClear.TabIndex = 2;
            this.Controls.Add(btnClear);

            // Group box for output
            grpOutput = new GroupBox();
            grpOutput.Text = "Result";
            grpOutput.Location = new Point(20, 105);
            grpOutput.Size = new Size(380, 90);
            this.Controls.Add(grpOutput);

            // Result title label (inside group)
            lblResultTitle = new Label();
            lblResultTitle.Text = "";
            lblResultTitle.Location = new Point(10, 20);
            lblResultTitle.AutoSize = true;
            grpOutput.Controls.Add(lblResultTitle);

            // Result label (multiline)
            lblResult = new Label();
            lblResult.Text = "";
            lblResult.Location = new Point(10, 40);
            lblResult.Size = new Size(360, 40);
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Padding = new Padding(6);
            grpOutput.Controls.Add(lblResult);

            // Accessibility
            this.AcceptButton = btnCalculate;
            this.CancelButton = btnClear;
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtChecks.Text = string.Empty;
            lblResult.Text = string.Empty;
            lblResultTitle.Text = string.Empty;
            txtChecks.Focus();
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            lblResult.Text = string.Empty;
            lblResultTitle.Text = string.Empty;

            string input = txtChecks.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                lblResultTitle.Text = "Error:";
                lblResult.Text = "Please enter the number of checks.";
                return;
            }

            if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int checks))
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
            return 0.04m; // 60 or more
        }
    }
}
