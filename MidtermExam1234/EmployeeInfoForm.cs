using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace MidtermExam1234
{
    public partial class EmployeeInfoForm : Form
    {
        private readonly BindingList<EmployeeInfoItem> employees = new BindingList<EmployeeInfoItem>();

        public EmployeeInfoForm()
        {
            InitializeComponent();
            gridEmployees.AutoGenerateColumns = false;
            gridEmployees.DataSource = employees;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeId.Text) || string.IsNullOrWhiteSpace(txtEmployeeName.Text))
            {
                MessageBox.Show("Enter employee ID and name.", "Employee Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (employees.Any(x => x.EmployeeId.Equals(txtEmployeeId.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Employee ID already exists.", "Employee Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            employees.Add(new EmployeeInfoItem
            {
                EmployeeId = txtEmployeeId.Text.Trim(),
                Name = txtEmployeeName.Text.Trim(),
                Position = txtPosition.Text.Trim()
            });

            txtEmployeeId.Clear();
            txtEmployeeName.Clear();
            txtPosition.Clear();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            var current = gridEmployees.CurrentRow != null ? gridEmployees.CurrentRow.DataBoundItem as EmployeeInfoItem : null;
            if (current == null)
            {
                return;
            }

            employees.Remove(current);
        }
    }

    public class EmployeeInfoItem
    {
        public string EmployeeId { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
    }
}
