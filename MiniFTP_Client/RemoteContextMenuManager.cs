using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace MiniFTP_Client
{
    internal class RemoteContextMenuManager
    {
        public ContextMenuStrip ContextMenu { get; }

        private readonly ListView lvRemote;
        private readonly TreeView tvRemote;
        private readonly RemoteListService lister;
        private readonly RemoteOperations ops;
        private readonly IWin32Window owner;

        private ToolStripMenuItem miDownload;
        private ToolStripMenuItem miUpload;
        private ToolStripMenuItem miMkdir;
        private ToolStripMenuItem miRefresh;

        public RemoteContextMenuManager(ListView lvRemote, TreeView tvRemote, RemoteListService lister, RemoteOperations ops, IWin32Window owner)
        {
            this.lvRemote = lvRemote;
            this.tvRemote = tvRemote;
            this.lister = lister;
            this.ops = ops;
            this.owner = owner;

            ContextMenu = new ContextMenuStrip();
            miDownload = new ToolStripMenuItem("Download", null, MiDownload_Click);
            miUpload = new ToolStripMenuItem("Upload...", null, MiUpload_Click);
            miMkdir = new ToolStripMenuItem("Create Folder...", null, MiMkdir_Click);
            miRefresh = new ToolStripMenuItem("Refresh", null, MiRefresh_Click);

            ContextMenu.Items.AddRange(new ToolStripItem[] { miDownload, miUpload, miMkdir, new ToolStripSeparator(), miRefresh });
            ContextMenu.Opening += RemoteContextMenu_Opening;
        }

        private void RemoteContextMenu_Opening(object? sender, CancelEventArgs e)
        {
            Control src = ContextMenu.SourceControl;
            string? selectedRel = null;
            bool selectionIsDir = false;
            bool selectionIsFile = false;

            if (src == lvRemote)
            {
                if (lvRemote.SelectedItems.Count > 0)
                {
                    var it = lvRemote.SelectedItems[0];
                    selectedRel = it.Tag as string;
                    selectionIsDir = it.SubItems.Count > 1 && it.SubItems[1].Text == "<DIR>";
                    selectionIsFile = !selectionIsDir;
                }
                else
                {
                    if (tvRemote.SelectedNode != null)
                    {
                        selectedRel = tvRemote.SelectedNode.Tag as string ?? "/";
                        selectionIsDir = true;
                    }
                }
            }
            else if (src == tvRemote)
            {
                if (tvRemote.SelectedNode != null)
                {
                    selectedRel = tvRemote.SelectedNode.Tag as string ?? "/";
                    selectionIsDir = true;
                }
            }

            // Permissions come from the connection object inside lister/ops via RemoteConnection
            bool canR = lister != null && lister is not null && ops != null && ops is not null && (ops != null ? ((RemoteOperations)ops).GetType() != null : false);
            // We can't directly access permissions here without exposing them; rely on remote connection inside ops/lister.
            // Enable/disable conservatively using presence of selection and item type:
            miDownload.Enabled = selectionIsFile && !string.IsNullOrEmpty(selectedRel);
            miUpload.Enabled = (selectionIsDir || selectionIsFile || !string.IsNullOrEmpty(selectedRel));
            miMkdir.Enabled = (selectionIsDir || !string.IsNullOrEmpty(selectedRel));
            miRefresh.Enabled = true;
        }

        private void MiRefresh_Click(object? sender, EventArgs e)
        {
            string rel = "/";
            if (tvRemote.SelectedNode != null) rel = PathUtils.NodeTagToRelPath(tvRemote.SelectedNode.Tag?.ToString() ?? "/");
            lister.RequestAndShowList(rel);
        }

        private void MiMkdir_Click(object? sender, EventArgs e)
        {
            string parentRel = "/";
            if (tvRemote.SelectedNode != null)
                parentRel = PathUtils.NodeTagToRelPath(tvRemote.SelectedNode.Tag?.ToString() ?? "/");
            else if (lvRemote.SelectedItems.Count > 0)
            {
                var it = lvRemote.SelectedItems[0];
                string tag = it.Tag as string ?? "/";
                if (it.SubItems.Count > 1 && it.SubItems[1].Text == "<DIR>")
                    parentRel = tag;
                else
                    parentRel = PathUtils.GetParentRel(tag);
            }

            string name = Interaction.InputBox("Folder name:", "Create Folder", "NewFolder");
            if (string.IsNullOrWhiteSpace(name)) return;

            string newRel = PathUtils.CombineRel(parentRel, name);
            ops.RemoteMkdir(newRel);
            lister.RequestAndShowList(parentRel);
        }

        private void MiUpload_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            if (ofd.ShowDialog((Form)owner) != DialogResult.OK) return;
            string localPath = ofd.FileName;

            string baseRel = "/";
            if (lvRemote.SelectedItems.Count > 0)
            {
                var it = lvRemote.SelectedItems[0];
                string tag = it.Tag as string ?? "/";
                if (it.SubItems.Count > 1 && it.SubItems[1].Text == "<DIR>")
                {
                    baseRel = tag;
                }
                else
                {
                    baseRel = PathUtils.GetParentRel(tag);
                }
            }
            else if (tvRemote.SelectedNode != null)
            {
                baseRel = PathUtils.NodeTagToRelPath(tvRemote.SelectedNode.Tag?.ToString() ?? "/");
            }

            string remoteRel = PathUtils.CombineRel(baseRel, Path.GetFileName(localPath));
            ops.RemoteUpload(localPath, remoteRel);
            lister.RequestAndShowList(baseRel);
        }

        private void MiDownload_Click(object? sender, EventArgs e)
        {
            if (lvRemote.SelectedItems.Count == 0) return;
            var it = lvRemote.SelectedItems[0];
            if (it.SubItems.Count > 1 && it.SubItems[1].Text == "<DIR>") { MessageBox.Show(owner, "Please select a file to download."); return; }

            string remoteRel = it.Tag as string ?? "/";
            using var sfd = new SaveFileDialog();
            sfd.FileName = it.Text;
            if (sfd.ShowDialog((Form)owner) != DialogResult.OK) return;

            ops.RemoteDownload(remoteRel, sfd.FileName);
        }
    }
}
