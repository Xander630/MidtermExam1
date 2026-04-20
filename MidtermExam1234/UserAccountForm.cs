using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace MidtermExam1234
{
    public partial class UserAccountForm : Form
    {
        private readonly BindingList<UserAccountItem> users = new BindingList<UserAccountItem>();

        public UserAccountForm()
        {
            InitializeComponent();
            gridUsers.AutoGenerateColumns = false;
            gridUsers.DataSource = users;
            cmbRole.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Enter a username.", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (users.Any(u => u.Username.Equals(txtUsername.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Username already exists.", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            users.Add(new UserAccountItem
            {
                Username = txtUsername.Text.Trim(),
                Role = cmbRole.Text
            });

            txtUsername.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var current = gridUsers.CurrentRow != null ? gridUsers.CurrentRow.DataBoundItem as UserAccountItem : null;
            if (current == null)
            {
                return;
            }

            users.Remove(current);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var current = gridUsers.CurrentRow != null ? gridUsers.CurrentRow.DataBoundItem as UserAccountItem : null;
            if (current == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Enter a username.", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            current.Username = txtUsername.Text.Trim();
            current.Role = cmbRole.Text;
            gridUsers.Refresh();
        }

        private void gridUsers_SelectionChanged(object sender, EventArgs e)
        {
            var current = gridUsers.CurrentRow != null ? gridUsers.CurrentRow.DataBoundItem as UserAccountItem : null;
            if (current == null)
            {
                return;
            }

            txtUsername.Text = current.Username;
            cmbRole.Text = current.Role;
        }
    }

    public class UserAccountItem
    {
        public string Username { get; set; }
        public string Role { get; set; }
    }
}
