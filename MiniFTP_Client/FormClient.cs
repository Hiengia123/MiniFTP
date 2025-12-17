using System;
using System.Windows.Forms;

namespace MiniFTP_Client
{
    public partial class FormClient : Form
    {
        //private LocalFileManager localFileManager;
        //private LocalTreeView localTreeView;

        // New service objects
        private RemoteConnection remoteConnection;
        private RemoteListService remoteListService;
        private RemoteOperations remoteOperations;
        private RemoteContextMenuManager remoteContextMenuManager;

        public FormClient()
        {
            InitializeComponent();

            //localFileManager = new LocalFileManager(lvLocal);
            //localTreeView = new LocalTreeView(tvLocalSite);

            //localTreeView.LoadLocalDrives();

            btnDiscn.Enabled = false;

            // remote helpers
            remoteConnection = new RemoteConnection();
            remoteListService = new RemoteListService(remoteConnection, lvRemote, tvRemoteSite, this);
            remoteOperations = new RemoteOperations(remoteConnection, this);
            remoteContextMenuManager = new RemoteContextMenuManager(lvRemote, tvRemoteSite, remoteListService, remoteOperations, this);

            lvRemote.ContextMenuStrip = remoteContextMenuManager.ContextMenu;
            tvRemoteSite.ContextMenuStrip = remoteContextMenuManager.ContextMenu;

            // Auto-resize columns on form resize
            this.Resize += FormClient_Resize;
            AdjustListViewColumns();
        }

        private void FormClient_Resize(object sender, EventArgs e)
        {
            AdjustListViewColumns();
        }

        private void AdjustListViewColumns()
        {
            if (lvRemote.Columns.Count >= 3)
            {
                int totalWidth = lvRemote.ClientSize.Width - 4;
                lvRemote.Columns[0].Width = (int)(totalWidth * 0.35); // Name: 40%
                lvRemote.Columns[1].Width = (int)(totalWidth * 0.25); // Size: 25%
                lvRemote.Columns[2].Width = (int)(totalWidth * 0.40); // Modified: 35%
            }
        }

        //private void tvLocalSite_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        //{
        //    localTreeView.ExpandNode(e.Node);
        //}

        //private void tvLocalSite_AfterSelect(object sender, TreeViewEventArgs e)
        //{
        //    string path = e.Node.Tag.ToString();
        //    localFileManager.ShowLocalFiles(path);
        //}

        private void tvRemoteSite_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            var node = e.Node;
            string relPath = PathUtils.NodeTagToRelPath(node.Tag?.ToString() ?? "/");
            var entries = remoteListService.RequestList(relPath);
            if (entries == null) return;

            node.Nodes.Clear();
            foreach (var ent in entries)
            {
                if (ent.Type == RemoteEntryType.Dir)
                {
                    string childRel = PathUtils.CombineRel(relPath, ent.Name);
                    TreeNode child = new TreeNode(ent.Name) { Tag = childRel };
                    child.Nodes.Add("");
                    node.Nodes.Add(child);
                }
            }
        }

        private void tvRemoteSite_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string relPath = PathUtils.NodeTagToRelPath(e.Node.Tag?.ToString() ?? "/");
            remoteListService.RequestAndShowList(relPath);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                string host = tbHost.Text.Trim();
                int port = int.Parse(tbPort.Text);
                string user = tbUser.Text.Trim();
                string pass = tbPass.Text.Trim();

                if (!remoteConnection.Connect(host, port, user, pass, out string err))
                {
                    MessageBox.Show(this, $"Login failed: {err}");
                    return;
                }

                MessageBox.Show(this, "Login success. Connected to server!");
                btnConnect.Enabled = false;
                btnDiscn.Enabled = true;

                PopulateRemoteRootAndList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error: {ex.Message}");
            }
        }

        private void PopulateRemoteRootAndList()
        {
            tvRemoteSite.Nodes.Clear();
            string display = $"{remoteConnection.AssignedRootName}\\";
            TreeNode root = new TreeNode(display) { Tag = "/" };
            root.Nodes.Add("");
            tvRemoteSite.Nodes.Add(root);
            root.Expand();
            remoteListService.RequestAndShowList("/");
        }

        private void btnDiscn_Click(object sender, EventArgs e)
        {
            try
            {
                remoteConnection.Disconnect();

                btnConnect.Enabled = true;
                btnDiscn.Enabled = false;

                MessageBox.Show(this, "Disconnected from server");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error: {ex.Message}");
            }
        }
    }
}
