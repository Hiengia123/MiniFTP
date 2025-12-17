using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MiniFTP_Client
{
    internal enum RemoteEntryType { Dir, File }
    internal record RemoteEntry(RemoteEntryType Type, string Name, long Size, DateTime LastWriteUtc);

    internal class RemoteListService
    {
        private readonly RemoteConnection conn;
        private readonly ListView lvRemote;
        private readonly TreeView tvRemote;
        private readonly IWin32Window owner;

        public RemoteListService(RemoteConnection conn, ListView lvRemote, TreeView tvRemote, IWin32Window owner)
        {
            this.conn = conn;
            this.lvRemote = lvRemote;
            this.tvRemote = tvRemote;
            this.owner = owner;
        }

        // Requests list and returns parsed entries or null on error.
        public List<RemoteEntry>? RequestList(string relPath)
        {
            if (conn == null || conn.Stream == null) return null;
            try
            {
                string msg = $"LIST|{relPath}";
                byte[] buf = Encoding.UTF8.GetBytes(msg);
                conn.Stream.Write(buf, 0, buf.Length);

                // read response
                byte[] buffer = new byte[8192];
                int bytes = conn.Stream.Read(buffer, 0, buffer.Length);
                if (bytes <= 0) return null;

                string resp = Encoding.UTF8.GetString(buffer, 0, bytes);
                if (resp.StartsWith("LISTRESP"))
                {
                    var lines = resp.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries).Skip(1);
                    var list = new List<RemoteEntry>();
                    foreach (var line in lines)
                    {
                        if (line.StartsWith("DIR|"))
                        {
                            var name = line.Substring("DIR|".Length);
                            list.Add(new RemoteEntry(RemoteEntryType.Dir, name, 0, DateTime.MinValue));
                        }
                        else if (line.StartsWith("FILE|"))
                        {
                            var parts = line.Split('|');
                            if (parts.Length >= 4 && long.TryParse(parts[2], out long size) && DateTime.TryParse(parts[3], null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime lw))
                            {
                                list.Add(new RemoteEntry(RemoteEntryType.File, parts[1], size, lw));
                            }
                            else if (parts.Length >= 3 && long.TryParse(parts[2], out size))
                            {
                                list.Add(new RemoteEntry(RemoteEntryType.File, parts[1], size, DateTime.MinValue));
                            }
                        }
                        else if (line.StartsWith("ERR|"))
                        {
                            var em = line.Substring("ERR|".Length);
                            MessageBox.Show(owner, $"Server error: {em}");
                            return null;
                        }
                    }
                    return list;
                }
                else if (resp.StartsWith("ERR|"))
                {
                    var em = resp.Substring("ERR|".Length);
                    MessageBox.Show(owner, $"Server error: {em}");
                    return null;
                }
                else
                {
                    // unexpected
                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, $"Error requesting list: {ex.Message}");
                return null;
            }
        }

        // Requests and fills lvRemote
        public void RequestAndShowList(string relPath)
        {
            var entries = RequestList(relPath);
            if (entries == null) return;

            lvRemote.Items.Clear();
            foreach (var ent in entries)
            {
                if (ent.Type == RemoteEntryType.Dir)
                {
                    var item = new ListViewItem(ent.Name);
                    item.SubItems.Add("<DIR>");
                    item.SubItems.Add("");
                    item.Tag = PathUtils.CombineRel(relPath, ent.Name); // store relative path
                    lvRemote.Items.Add(item);
                }
                else
                {
                    var item = new ListViewItem(ent.Name);
                    item.SubItems.Add(ent.Size.ToString("N0"));
                    item.SubItems.Add(ent.LastWriteUtc.ToLocalTime().ToString());
                    item.Tag = PathUtils.CombineRel(relPath, ent.Name);
                    lvRemote.Items.Add(item);
                }
            }
        }
    }
}
