using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace MidtermExam1234
{
    public partial class PosForm : Form
    {
        public PosForm()
        {
            InitializeComponent();
            PopulateMenu();
        }

        private void PopulateMenu()
        {
            flowMenu.Controls.Clear();

            foreach (var product in PosCatalog.GetProducts())
            {
                var button = new Button
                {
                    Width = 170,
                    Height = 120,
                    Tag = product,
                    BackColor = Color.WhiteSmoke,
                    FlatStyle = FlatStyle.Flat,
                    Margin = new Padding(8),
                    TextAlign = ContentAlignment.BottomCenter,
                    TextImageRelation = TextImageRelation.ImageAboveText
                };

                if (product.Image != null)
                {
                    button.Image = new Bitmap(product.Image, new Size(140, 70));
                    button.Text = product.Name + Environment.NewLine + product.Price.ToString("0.00");
                }
                else
                {
                    button.Text = "NO IMAGE" + Environment.NewLine + product.Name + Environment.NewLine + product.Price.ToString("0.00");
                }

                button.Click += ProductButton_Click;
                flowMenu.Controls.Add(button);
            }
        }

        private void ProductButton_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null)
            {
                return;
            }

            var product = button.Tag as PosProduct;
            if (product == null)
            {
                return;
            }

            var existingRow = orderGrid.Rows
                .Cast<DataGridViewRow>()
                .FirstOrDefault(r => r.Cells[0].Value != null && r.Cells[0].Value.ToString() == product.Name);

            if (existingRow != null)
            {
                var qty = Convert.ToInt32(existingRow.Cells[1].Value) + 1;
                existingRow.Cells[1].Value = qty;
                existingRow.Cells[3].Value = (qty * product.Price).ToString("0.00");
            }
            else
            {
                orderGrid.Rows.Add(product.Name, 1, product.Price.ToString("0.00"), product.Price.ToString("0.00"));
            }

            UpdateTotals();
        }

        private void UpdateTotals()
        {
            decimal total = 0m;

            foreach (DataGridViewRow row in orderGrid.Rows)
            {
                if (row.Cells[3].Value == null)
                {
                    continue;
                }

                decimal lineTotal;
                if (decimal.TryParse(row.Cells[3].Value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out lineTotal))
                {
                    total += lineTotal;
                }
            }

            txtTotal.Text = total.ToString("0.00");
            ComputeChange();
        }

        private void txtCash_TextChanged(object sender, EventArgs e)
        {
            ComputeChange();
        }

        private void ComputeChange()
        {
            decimal total;
            decimal cash;

            if (!decimal.TryParse(txtTotal.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out total))
            {
                total = 0m;
            }

            if (!decimal.TryParse(txtCash.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out cash))
            {
                txtChange.Text = "0.00";
                return;
            }

            var change = cash - total;
            txtChange.Text = (change < 0 ? 0 : change).ToString("0.00");
        }

        private void Keypad_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null)
            {
                return;
            }

            if (button.Text == "C")
            {
                txtCash.Clear();
                return;
            }

            if (button.Text == "." && txtCash.Text.Contains("."))
            {
                return;
            }

            txtCash.Text += button.Text;
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (orderGrid.Rows.Count == 0)
            {
                MessageBox.Show("Please add items first.", "POS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal total;
            decimal cash;

            if (!decimal.TryParse(txtTotal.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out total) ||
                !decimal.TryParse(txtCash.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out cash) || cash < total)
            {
                MessageBox.Show("Insufficient cash rendered.", "POS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Transaction complete.", "POS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            orderGrid.Rows.Clear();
            txtTotal.Text = "0.00";
            txtCash.Text = string.Empty;
            txtChange.Text = "0.00";
        }
    }
}
