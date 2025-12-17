using System;
using System.Windows.Forms;

namespace MiniFTP_Server
{
    public partial class EditUser : Form
    {
        public UserAccount Account { get; private set; } = null!;
        private UserAccount? _originalAccount; // Store original for password preservation

        public EditUser()
        {
            InitializeComponent();
        }

        public EditUser(UserAccount account) : this()
        {
            if (account != null)
            {
                _originalAccount = account;
                txtUsername.Text = account.Username;
                // Don't show hashed password in text field (leave empty for editing)
                txtPassword.Text = string.Empty;
                txtRootPath.Text = account.RootPath;
                txtPermission.Text = account.Permission;
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Select root folder for this user";
                if (!string.IsNullOrWhiteSpace(txtRootPath.Text))
                    dlg.SelectedPath = txtRootPath.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    txtRootPath.Text = dlg.SelectedPath;
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show(this, "Username is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            string password;
            
            // If editing existing user and password is empty, keep old password
            if (_originalAccount != null && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                password = _originalAccount.Password; // Keep existing hashed password
            }
            else if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                // New user must have password
                MessageBox.Show(this, "Password is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }
            else
            {
                // Hash new password
                password = PasswordHelper.HashPassword(txtPassword.Text);
            }
            
            Account = new UserAccount
            {
                Username = txtUsername.Text.Trim(),
                Password = password,
                RootPath = string.IsNullOrWhiteSpace(txtRootPath.Text) ? @"E:\Share" : txtRootPath.Text.Trim(),
                Permission = txtPermission.Text?.Trim() ?? string.Empty
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
