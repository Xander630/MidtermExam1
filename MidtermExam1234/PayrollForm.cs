using System;
using System.Globalization;
using System.Windows.Forms;

namespace MidtermExam1234
{
    public partial class PayrollForm : Form
    {
        public PayrollForm()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            decimal rate;
            decimal hours;

            if (!decimal.TryParse(txtRate.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out rate) ||
                !decimal.TryParse(txtHours.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out hours))
            {
                MessageBox.Show("Enter valid numeric values.", "Payroll", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var gross = rate * hours;
            txtGross.Text = gross.ToString("0.00");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEmployee.Clear();
            txtRate.Text = "0.00";
            txtHours.Text = "0.00";
            txtGross.Text = "0.00";
        }
    }
}
