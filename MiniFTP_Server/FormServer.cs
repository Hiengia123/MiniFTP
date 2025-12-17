using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace MiniFTP_Server
{
    public partial class FormServer : Form
    {
        private readonly AccountService accountService;
        private readonly ServerListener serverListener;
        private readonly string shareRoot = @"D:\Share";

        public FormServer()
        {
            InitializeComponent();

            // subscribe to log events
            ServerLog.LogReceived += OnServerLogReceived;
            this.FormClosed += (s, e) => ServerLog.LogReceived -= OnServerLogReceived;

            accountService = new AccountService();
            accountService.Load();

            serverListener = new ServerListener(accountService, shareRoot);

            LoadShareTree();
            LoadAccountsToListView();

            tbStatus.Text = "Stopped";
            btnStop.Enabled = false;

            // Auto-resize columns on form resize
            this.Resize += FormServer_Resize;
            AdjustListViewColumns();
        }

        private void FormServer_Resize(object sender, EventArgs e)
        {
            AdjustListViewColumns();
        }

        private void AdjustListViewColumns()
        {
            // lvAccount columns
            if (lvAccount.Columns.Count >= 4)
            {
                int totalWidth = lvAccount.ClientSize.Width - 4;
                lvAccount.Columns[0].Width = (int)(totalWidth * 0.15); // User: 15%
                lvAccount.Columns[1].Width = (int)(totalWidth * 0.15); // Pass: 15%
                lvAccount.Columns[2].Width = (int)(totalWidth * 0.40); // Root Path: 40%
                lvAccount.Columns[3].Width = (int)(totalWidth * 0.30); // Permission: 30%
            }

            // lvShare columns
            if (lvShare.Columns.Count >= 3)
            {
                int totalWidth = lvShare.ClientSize.Width - 4;
                lvShare.Columns[0].Width = (int)(totalWidth * 0.35); // Name: 35%
                lvShare.Columns[1].Width = (int)(totalWidth * 0.25); // Size: 25%
                lvShare.Columns[2].Width = (int)(totalWidth * 0.40); // Modified: 40%
            }

            // lvLog columns
            if (lvLog.Columns.Count >= 4)
            {
                int totalWidth = lvLog.ClientSize.Width - 4;
                lvLog.Columns[0].Width = (int)(totalWidth * 0.20); // Time: 20%
                lvLog.Columns[1].Width = (int)(totalWidth * 0.25); // Client IP: 25%
                lvLog.Columns[2].Width = (int)(totalWidth * 0.20); // Action: 20%
                lvLog.Columns[3].Width = (int)(totalWidth * 0.35); // Details: 35%
            }
        }

        private void OnServerLogReceived(LogEntry entry)
        {
            if (lvLog.InvokeRequired)
            {
                lvLog.BeginInvoke(new Action(() => AddLogItem(entry)));
            }
            else
            {
                AddLogItem(entry);
            }
        }

        private void AddLogItem(LogEntry entry)
        {
            var item = new ListViewItem(entry.Time.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
            item.SubItems.Add(entry.ClientIP);
            item.SubItems.Add(entry.Action);
            item.SubItems.Add(entry.Details);
            lvLog.Items.Add(item);

            // keep the newest visible
            if (lvLog.IsHandleCreated && lvLog.Items.Count > 0)
            {
                // Using BeginInvoke for EnsureVisible can also prevent potential cross-thread issues or blocking
                lvLog.BeginInvoke(new Action(() => lvLog.EnsureVisible(lvLog.Items.Count - 1)));
            }
        }

        private void LoadShareTree()
        {
            string root = shareRoot;
            tvShare.Nodes.Clear();
            TreeNode rootNode = new TreeNode(root) { Tag = root };
            tvShare.Nodes.Add(rootNode);
            LoadSubDirectories(rootNode);
        }

        private void LoadSubDirectories(TreeNode node)
        {
            try
            {
                string path = node.Tag.ToString();
                foreach (var dir in Directory.GetDirectories(path))
                {
                    DirectoryInfo d = new DirectoryInfo(dir);
                    TreeNode sub = new TreeNode(d.Name) { Tag = d.FullName };
                    sub.Nodes.Add("");
                    node.Nodes.Add(sub);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        private void tvShare_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;
            node.Nodes.Clear();

            string path = node.Tag.ToString();
            try
            {
                foreach (var dir in Directory.GetDirectories(path))
                {
                    DirectoryInfo d = new DirectoryInfo(dir);
                    TreeNode sub = new TreeNode(d.Name) { Tag = d.FullName };
                    sub.Nodes.Add("");
                    node.Nodes.Add(sub);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        private void tvShare_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string selectedPath = e.Node.Tag.ToString();
            LoadShareList(selectedPath);
        }

        private void LoadShareList(string path)
        {
            lvShare.Items.Clear();

            foreach (var dir in Directory.GetDirectories(path))
            {
                DirectoryInfo d = new DirectoryInfo(dir);
                var item = new ListViewItem(d.Name);
                item.SubItems.Add("<DIR>");
                item.SubItems.Add(d.LastWriteTime.ToString());
                lvShare.Items.Add(item);
            }

            foreach (var file in Directory.GetFiles(path))
            {
                FileInfo f = new FileInfo(file);
                var item = new ListViewItem(f.Name);
                item.SubItems.Add(f.Length.ToString("N0"));
                item.SubItems.Add(f.LastWriteTime.ToString());
                lvShare.Items.Add(item);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                int port = int.Parse(tbPort.Text);
                if (!serverListener.Start(port))
                {
                    MessageBox.Show($"Error starting server on port {port}");
                    return;
                }

                tbStatus.Text = "Running";
                btnStart.Enabled = false;
                btnStop.Enabled = true;

                MessageBox.Show($"Server started on port {port}", "Info");
                ServerLog.Log("Server", "Start", $"Started listening on port {port}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error starting server: {ex.Message}");
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            try
            {
                serverListener.Stop();

                tbStatus.Text = "Stopped";
                btnStart.Enabled = true;
                btnStop.Enabled = false;

                MessageBox.Show("Server stopped", "Info");
                ServerLog.Log("Server", "Stop", "Server stopped");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error stopping server: {ex.Message}");
            }
        }

        private void LoadAccountsToListView()
        {
            lvAccount.Items.Clear();
            foreach (var acc in accountService.Accounts)
            {
                var item = new ListViewItem(acc.Username);
                item.SubItems.Add(acc.Password);
                item.SubItems.Add(acc.RootPath);
                item.SubItems.Add(acc.Permission);
                lvAccount.Items.Add(item);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dlg = new EditUser())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Account != null)
                {
                    string newUser = dlg.Account.Username.Trim();
                    if (accountService.Accounts.Any(a => string.Equals(a.Username, newUser, StringComparison.OrdinalIgnoreCase)))
                    {
                        MessageBox.Show(this, "Username already exists.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(dlg.Account.RootPath))
                    {
                        dlg.Account.RootPath = Path.Combine(shareRoot, newUser);
                    }

                    try { Directory.CreateDirectory(dlg.Account.RootPath); } catch { }

                    accountService.Accounts.Add(dlg.Account);
                    accountService.Save();

                    LoadAccountsToListView();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lvAccount.SelectedItems.Count == 0) return;
            var selectedItem = lvAccount.SelectedItems[0];
            int selectedIndex = selectedItem.Index;

            UserAccount? existing = null;
            if (selectedIndex >= 0 && selectedIndex < accountService.Accounts.Count)
            {
                existing = accountService.Accounts[selectedIndex];
            }
            else
            {
                string username = selectedItem.SubItems[0].Text;
                existing = accountService.Accounts.FirstOrDefault(a => a.Username == username);
            }

            UserAccount? copy = null;
            if (existing != null)
            {
                copy = new UserAccount
                {
                    Username = existing.Username,
                    Password = existing.Password,
                    RootPath = existing.RootPath,
                    Permission = existing.Permission
                };
            }

            using (var dlg = new EditUser(copy))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Account != null)
                {
                    string newUser = dlg.Account.Username.Trim();
                    if (!string.Equals(existing?.Username, newUser, StringComparison.OrdinalIgnoreCase) &&
                        accountService.Accounts.Any(a => string.Equals(a.Username, newUser, StringComparison.OrdinalIgnoreCase)))
                    {
                        MessageBox.Show(this, "Username already exists.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(dlg.Account.RootPath))
                    {
                        dlg.Account.RootPath = Path.Combine(shareRoot, newUser);
                    }

                    if (existing != null)
                    {
                        existing.Username = dlg.Account.Username;
                        existing.Password = dlg.Account.Password;
                        existing.RootPath = dlg.Account.RootPath;
                        existing.Permission = dlg.Account.Permission;
                    }
                    else
                    {
                        accountService.Accounts.Add(dlg.Account);
                    }

                    accountService.Save();
                    LoadAccountsToListView();

                    MessageBox.Show(this, "Account saved.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lvAccount.SelectedItems.Count == 0) return;
            var item = lvAccount.SelectedItems[0];
            string username = item.SubItems[0].Text;
            var acc = accountService.Accounts.FirstOrDefault(a => a.Username == username);
            if (acc != null)
            {
                accountService.Accounts.Remove(acc);
                accountService.Save();
            }
            lvAccount.Items.Remove(item);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            accountService.Accounts.Clear();
            foreach (ListViewItem item in lvAccount.Items)
            {
                accountService.Accounts.Add(new UserAccount
                {
                    Username = item.SubItems[0].Text,
                    Password = item.SubItems[1].Text,
                    RootPath = item.SubItems[2].Text,
                    Permission = item.SubItems[3].Text
                });
            }

            accountService.Save();
            MessageBox.Show("Saved!");
        }

        private void LoadUsers()
        {
            accountService.Load();
            LoadAccountsToListView();
        }
    }
}
