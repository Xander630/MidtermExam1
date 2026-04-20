using System;
using System.Windows.Forms;

namespace MidtermExam1234
{
    public partial class ReportsForm : Form
    {
        private readonly string reportTitle;

        public ReportsForm(string reportTitle)
        {
            InitializeComponent();
            this.reportTitle = reportTitle;
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            lblReportTitle.Text = reportTitle;
            LoadSampleData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            listReport.Items.Clear();
            listReport.Items.Add(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " - " + reportTitle + " generated");
            listReport.Items.Add("Summary: 12 records");
            listReport.Items.Add("Top Item: Pizza 5");
            listReport.Items.Add("Total Amount: 2450.00");
        }
    }
}
