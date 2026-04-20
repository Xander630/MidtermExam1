using System;
using System.Windows.Forms;

namespace MidtermExam1234
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ShowMdiChild(Form child)
        {
            child.MdiParent = this;
            child.Show();
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void OpenChildForm(string title)
        {
            var child = new Form
            {
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                Width = 600,
                Height = 350
            };

            ShowMdiChild(child);
        }

        private void OpenPosForm(string title)
        {
            var posForm = new PosForm
            {
                Text = title,
                Width = 1100,
                Height = 700
            };

            ShowMdiChild(posForm);
        }

        private void OpenPosAdminForm(string title)
        {
            var adminForm = new AdminPosForm
            {
                Text = title,
                Width = 1100,
                Height = 700
            };

            ShowMdiChild(adminForm);
        }

        private void posIncToolStripMenuItem_Click(object sender, EventArgs e) => OpenPosForm("4Jee POS Inc.");
        private void posOrderingToolStripMenuItem_Click(object sender, EventArgs e) => OpenPosForm("4Jee POS Ordering");
        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e) => OpenPosForm("Simple POS");
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e) => Close();

        private void adminPosIncToolStripMenuItem_Click(object sender, EventArgs e) => OpenPosAdminForm("Admin - 4Jee POS Inc.");
        private void adminPosOrderingToolStripMenuItem_Click(object sender, EventArgs e) => OpenPosAdminForm("Admin - 4Jee POS Ordering");

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowMdiChild(new UserAccountForm());
        }

        private void payrollApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowMdiChild(new PayrollForm());
        }

        private void employeeRegistrationPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowMdiChild(new EmployeeInfoForm());
        }

        private void salesReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowMdiChild(new ReportsForm("Sales Reports"));
        }

        private void productReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowMdiChild(new ReportsForm("Product Reports"));
        }

        private void employeesReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowMdiChild(new ReportsForm("Employees Reports"));
        }

        private void payrollReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowMdiChild(new ReportsForm("Payroll Reports"));
        }

        private void userReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowMdiChild(new ReportsForm("User Reports"));
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e) => LayoutMdi(MdiLayout.TileVertical);
        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e) => LayoutMdi(MdiLayout.TileHorizontal);
        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e) => LayoutMdi(MdiLayout.Cascade);

        private void toolStripButtonNew_Click(object sender, EventArgs e) => OpenPosForm("4Jee POS Inc.");

        private void toolStripButtonOpen_Click(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren)
            {
                child.Close();
            }
        }

        private void toolStripButtonSave_Click(object sender, EventArgs e) => Close();
    }
}
