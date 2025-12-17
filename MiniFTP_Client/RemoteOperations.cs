using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace MiniFTP_Client
{
    internal class RemoteOperations
    {
        private readonly RemoteConnection conn;
        private readonly IWin32Window owner;

        public RemoteOperations(RemoteConnection conn, IWin32Window owner)
        {
            this.conn = conn;
            this.owner = owner;
        }

        public void RemoteMkdir(string remoteRel)
        {
            if (!conn.HasPermission('C'))
            {
                MessageBox.Show(owner, "No permission to create folders on server.");
                return;
            }
            try
            {
                string msg = $"MKDIR|{remoteRel}";
                byte[] b = Encoding.UTF8.GetBytes(msg);
                conn.Stream.Write(b, 0, b.Length);

                byte[] buffer = new byte[1024];
                int bytes = conn.Stream.Read(buffer, 0, buffer.Length);
                if (bytes <= 0) { MessageBox.Show(owner, "No response from server."); return; }
                string resp = Encoding.UTF8.GetString(buffer, 0, bytes);
                if (resp.StartsWith("OK"))
                {
                    MessageBox.Show(owner, "Folder created.");
                }
                else if (resp.StartsWith("ERR|"))
                {
                    MessageBox.Show(owner, "Server error: " + resp.Substring(4));
                }
                else
                {
                    MessageBox.Show(owner, "Unexpected response: " + resp);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, $"Error creating folder: {ex.Message}");
            }
        }

        public void RemoteUpload(string localFilePath, string remoteRel)
        {
            if (!conn.HasPermission('U'))
            {
                MessageBox.Show(owner, "No permission to upload to server.");
                return;
            }

            try
            {
                FileInfo fi = new FileInfo(localFilePath);
                if (!fi.Exists) { MessageBox.Show(owner, "Local file not found."); return; }

                long length = fi.Length;
                string header = $"UPLOAD|{remoteRel}|{length}";
                byte[] hdr = Encoding.UTF8.GetBytes(header);
                conn.Stream.Write(hdr, 0, hdr.Length);

                // wait for READY
                byte[] buffer = new byte[8192];
                int bytes = conn.Stream.Read(buffer, 0, buffer.Length);
                if (bytes <= 0) { MessageBox.Show(owner, "No response from server."); return; }
                string resp = Encoding.UTF8.GetString(buffer, 0, bytes);
                if (!resp.StartsWith("READY"))
                {
                    if (resp.StartsWith("ERR|")) MessageBox.Show(owner, "Server error: " + resp.Substring(4));
                    else MessageBox.Show(owner, "Unexpected response: " + resp);
                    return;
                }

                // send file bytes
                using (var fs = new FileStream(localFilePath, FileMode.Open, FileAccess.Read))
                {
                    int read;
                    while ((read = fs.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        conn.Stream.Write(buffer, 0, read);
                    }
                }

                // read final response
                bytes = conn.Stream.Read(buffer, 0, buffer.Length);
                if (bytes <= 0) { MessageBox.Show(owner, "No response after upload."); return; }
                resp = Encoding.UTF8.GetString(buffer, 0, bytes);
                if (resp.StartsWith("OK"))
                {
                    MessageBox.Show(owner, "Upload completed.");
                }
                else if (resp.StartsWith("ERR|"))
                {
                    MessageBox.Show(owner, "Server error: " + resp.Substring(4));
                }
                else
                {
                    MessageBox.Show(owner, "Unexpected response: " + resp);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, $"Upload error: {ex.Message}");
            }
        }

        public void RemoteDownload(string remoteRel, string localFilePath)
        {
            if (!conn.HasPermission('R'))
            {
                MessageBox.Show(owner, "No permission to download files from server.");
                return;
            }

            try
            {
                string header = $"DOWNLOAD|{remoteRel}";
                byte[] hdr = Encoding.UTF8.GetBytes(header);
                conn.Stream.Write(hdr, 0, hdr.Length);

                // read header line (we expect DOWNRESP|<length>\n or ERR|...)
                using (var ms = new MemoryStream())
                {
                    byte[] buffer = new byte[8192];
                    // read until newline to get header
                    while (true)
                    {
                        int b = conn.Stream.ReadByte();
                        if (b == -1) throw new IOException("Connection closed");
                        ms.WriteByte((byte)b);
                        if (b == (byte)'\n') break;
                    }
                    string respHdr = Encoding.UTF8.GetString(ms.ToArray()).Trim();
                    if (respHdr.StartsWith("ERR|"))
                    {
                        MessageBox.Show(owner, "Server error: " + respHdr.Substring(4));
                        return;
                    }
                    if (!respHdr.StartsWith("DOWNRESP|"))
                    {
                        MessageBox.Show(owner, "Unexpected response: " + respHdr);
                        return;
                    }

                    var parts = respHdr.Split('|');
                    if (parts.Length < 2 || !long.TryParse(parts[1], out long length))
                    {
                        MessageBox.Show(owner, "Invalid download header.");
                        return;
                    }

                    // read exact 'length' bytes
                    long remaining = length;
                    using (var fs = new FileStream(localFilePath, FileMode.Create, FileAccess.Write))
                    {
                        while (remaining > 0)
                        {
                            int toRead = (int)Math.Min(buffer.Length, remaining);
                            int read = conn.Stream.Read(buffer, 0, toRead);
                            if (read <= 0) throw new IOException("Connection closed during download");
                            fs.Write(buffer, 0, read);
                            remaining -= read;
                        }
                    }

                    MessageBox.Show(owner, "Download completed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, $"Download error: {ex.Message}");
            }
        }
    }
}
