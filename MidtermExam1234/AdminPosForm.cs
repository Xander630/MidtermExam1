using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace MidtermExam1234
{
    public partial class AdminPosForm : Form
    {
        private Image selectedImage;

        public AdminPosForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";
            cmbProduct.DataSource = PosCatalog.GetProducts();
            RefreshPreviewTiles();
            if (cmbProduct.Items.Count > 0)
            {
                cmbProduct.SelectedIndex = 0;
            }
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            var product = cmbProduct.SelectedItem as PosProduct;
            if (product == null)
            {
                return;
            }

            txtName.Text = product.Name;
            txtPrice.Text = product.Price.ToString("0.00");
            selectedImage = product.Image;
            picPreview.Image = selectedImage;
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                dialog.Title = "Select Product Image";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    using (var stream = File.OpenRead(dialog.FileName))
                    {
                        selectedImage = Image.FromStream(stream);
                    }

                    picPreview.Image = selectedImage;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var product = cmbProduct.SelectedItem as PosProduct;
            if (product == null)
            {
                return;
            }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out price))
            {
                MessageBox.Show("Please enter a valid price.", "POS Admin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a product name.", "POS Admin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PosCatalog.UpdateProduct(product.Id, txtName.Text.Trim(), price, selectedImage);
            MessageBox.Show("Product updated.", "POS Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);

            var selectedId = product.Id;
            cmbProduct.DataSource = null;
            cmbProduct.DataSource = PosCatalog.GetProducts();
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";

            for (var i = 0; i < cmbProduct.Items.Count; i++)
            {
                var item = cmbProduct.Items[i] as PosProduct;
                if (item != null && item.Id == selectedId)
                {
                    cmbProduct.SelectedIndex = i;
                    break;
                }
            }

            RefreshPreviewTiles();
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            selectedImage = null;
            picPreview.Image = null;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtPrice.Text = "0.00";
            selectedImage = null;
            picPreview.Image = null;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void RefreshPreviewTiles()
        {
            flowPreview.Controls.Clear();

            foreach (var product in PosCatalog.GetProducts())
            {
                var panel = new Panel
                {
                    Width = 170,
                    Height = 150,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(8)
                };

                var picture = new PictureBox
                {
                    Width = 164,
                    Height = 95,
                    Left = 2,
                    Top = 2,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = product.Image
                };

                var label = new Label
                {
                    AutoSize = false,
                    Width = 164,
                    Height = 45,
                    Left = 2,
                    Top = 101,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Text = (product.Image == null ? "NO IMAGE" : string.Empty) + Environment.NewLine + product.Name + " - " + product.Price.ToString("0.00")
                };

                panel.Controls.Add(picture);
                panel.Controls.Add(label);
                flowPreview.Controls.Add(panel);
            }
        }
    }
}
