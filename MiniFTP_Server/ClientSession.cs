using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using System.Diagnostics;

namespace MiniFTP_Server
{
    internal static class ClientSession
    {
        internal class SessionParams
        {
            public TcpClient? Client { get; set; }
            public List<UserAccount>? Accounts { get; set; }
            public string? ShareRoot { get; set; }
        }

        public static void HandleClient(object? obj)
        {
            if (obj is not SessionParams p || p.Client == null || p.Accounts == null || p.ShareRoot == null)
            {
                return;
            }

            TcpClient client = p.Client;
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[8192];

            // get remote IP for logging
            string remote = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";

            try
            {
                int bytes = stream.Read(buffer, 0, buffer.Length);
                if (bytes <= 0) { client.Close(); return; }

                string request = Encoding.UTF8.GetString(buffer, 0, bytes).Trim();

                if (!request.StartsWith("LOGIN|"))
                {
                    client.Close();
                    return;
                }

                var parts = request.Split('|');
                if (parts.Length < 3)
                {
                    stream.Write(Encoding.UTF8.GetBytes("FAIL"), 0, 4);
                    client.Close();
                    ServerLog.Log(remote, "Login", "InvalidHeader");
                    return;
                }

                string user = parts[1];
                string pass = parts[2];

                var account = FindAccount(p.Accounts, user, pass);
                if (account == null)
                {
                    stream.Write(Encoding.UTF8.GetBytes("FAIL"), 0, 4);
                    client.Close();
                    ServerLog.Log(remote, "Login", $"Failed user={user}");
                    return;
                }

                ServerLog.Log(remote, "Login", $"Success user={account.Username}");

                string userRootFull = string.IsNullOrWhiteSpace(account.RootPath)
                    ? Path.Combine(p.ShareRoot, account.Username)
                    : account.RootPath;

                try { Directory.CreateDirectory(userRootFull); } catch (Exception ex) { Debug.WriteLine(ex); }

                string okMsg = $"OK|{account.Username}|{account.Permission}";
                stream.Write(Encoding.UTF8.GetBytes(okMsg), 0, Encoding.UTF8.GetByteCount(okMsg));

                // command loop
                while (true)
                {
                    int r = stream.Read(buffer, 0, buffer.Length);
                    if (r <= 0) break;
                    string cmd = Encoding.UTF8.GetString(buffer, 0, r).Trim();
                    if (string.IsNullOrEmpty(cmd)) continue;

                    // Log the received raw command (trim large payloads)
                    var cmdPreview = cmd.Length > 200 ? cmd.Substring(0, 200) + "..." : cmd;
                    //ServerLog.Log(remote, "Command", cmdPreview);

                    if (cmd.StartsWith("LIST|"))
                    {
                        HandleList(cmd.Substring("LIST|".Length), stream, userRootFull, remote);
                    }
                    else if (cmd.StartsWith("MKDIR|"))
                    {
                        HandleMkdir(cmd.Substring("MKDIR|".Length), stream, account, userRootFull, remote);
                    }
                    else if (cmd.StartsWith("UPLOAD|"))
                    {
                        HandleUpload(cmd, stream, account, userRootFull, buffer, remote);
                    }
                    else if (cmd.StartsWith("DOWNLOAD|"))
                    {
                        HandleDownload(cmd.Substring("DOWNLOAD|".Length), stream, account, userRootFull, buffer, remote);
                    }
                    else if (cmd.StartsWith("QUIT"))
                    {
                        ServerLog.Log(remote, "Quit", $"User {account.Username} disconnected");
                        break;
                    }
                    else
                    {
                        stream.Write(Encoding.UTF8.GetBytes("ERR|UnknownCommand"), 0, Encoding.UTF8.GetByteCount("ERR|UnknownCommand"));
                        ServerLog.Log(remote, "Error", "UnknownCommand");
                    }
                }

                client.Close();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ServerLog.Log(remote, "Exception", ex.Message);
                try { client.Close(); } catch { }
            }
        }

        private static UserAccount? FindAccount(List<UserAccount> accounts, string username, string password)
        {
            foreach (var a in accounts)
            {
                if (string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase) &&
                    PasswordHelper.VerifyPassword(password, a.Password))
                    return a;
            }
            return null;
        }

        private static bool HasPermission(string permissionString, char flag)
        {
            if (string.IsNullOrEmpty(permissionString)) return false;
            return permissionString.IndexOf(flag) >= 0;
        }

        private static void HandleList(string relPathRaw, NetworkStream stream, string userRootFull, string clientIp)
        {
            string relPath = relPathRaw.Trim();
            if (relPath == "/" || relPath == "\\" || string.IsNullOrWhiteSpace(relPath)) relPath = string.Empty;
            relPath = relPath.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
            string targetFull = Path.GetFullPath(Path.Combine(userRootFull, relPath));

            string userRootFullAbs = Path.GetFullPath(userRootFull);
            string userRootNormalized = userRootFullAbs.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string targetNormalized = targetFull.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            if (!targetNormalized.Equals(userRootNormalized, StringComparison.OrdinalIgnoreCase) &&
                !targetNormalized.StartsWith(userRootNormalized + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                stream.Write(Encoding.UTF8.GetBytes("ERR|AccessDenied"), 0, Encoding.UTF8.GetByteCount("ERR|AccessDenied"));
                ServerLog.Log(clientIp, "LIST", "AccessDenied");
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("LISTRESP");
            try
            {
                var dirs = Directory.GetDirectories(targetFull);
                foreach (var d in dirs)
                {
                    string name = Path.GetFileName(d);
                    sb.AppendLine($"DIR|{name}");
                }

                var files = Directory.GetFiles(targetFull);
                foreach (var f in files)
                {
                    var fi = new FileInfo(f);
                    sb.AppendLine($"FILE|{fi.Name}|{fi.Length}|{fi.LastWriteTimeUtc:o}");
                }
                ServerLog.Log(clientIp, "LIST", $"Ok path={relPath}");
            }
            catch (Exception ex)
            {
                sb.AppendLine($"ERR|{ex.Message}");
                ServerLog.Log(clientIp, "LIST", $"Error: {ex.Message}");
            }

            var resp = Encoding.UTF8.GetBytes(sb.ToString());
            stream.Write(resp, 0, resp.Length);
        }

        private static void HandleMkdir(string relRaw, NetworkStream stream, UserAccount account, string userRootFull, string clientIp)
        {
            if (!HasPermission(account.Permission, 'C'))
            {
                stream.Write(Encoding.UTF8.GetBytes("ERR|AccessDenied"), 0, Encoding.UTF8.GetByteCount("ERR|AccessDenied"));
                ServerLog.Log(clientIp, "MKDIR", $"AccessDenied user={account.Username}");
                return;
            }

            string rel = relRaw.Trim().Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
            string folderFull = Path.GetFullPath(Path.Combine(userRootFull, rel));

            string userRootFullAbs = Path.GetFullPath(userRootFull);
            string userRootNormalized = userRootFullAbs.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string targetNormalized = folderFull.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            if (!targetNormalized.Equals(userRootNormalized, StringComparison.OrdinalIgnoreCase) &&
                !targetNormalized.StartsWith(userRootNormalized + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                stream.Write(Encoding.UTF8.GetBytes("ERR|AccessDenied"), 0, Encoding.UTF8.GetByteCount("ERR|AccessDenied"));
                ServerLog.Log(clientIp, "MKDIR", $"AccessDenied path={rel} user={account.Username}");
                return;
            }

            try
            {
                Directory.CreateDirectory(folderFull);
                stream.Write(Encoding.UTF8.GetBytes("OK"), 0, 2);
                ServerLog.Log(clientIp, "MKDIR", $"Created {rel} user={account.Username}");
            }
            catch (Exception ex)
            {
                var em = $"ERR|{ex.Message}";
                var b = Encoding.UTF8.GetBytes(em);
                stream.Write(b, 0, b.Length);
                ServerLog.Log(clientIp, "MKDIR", $"Error: {ex.Message} user={account.Username}");
            }
        }

        private static void HandleUpload(string header, NetworkStream stream, UserAccount account, string userRootFull, byte[] buffer, string clientIp)
        {
            if (!HasPermission(account.Permission, 'U'))
            {
                stream.Write(Encoding.UTF8.GetBytes("ERR|AccessDenied"), 0, Encoding.UTF8.GetByteCount("ERR|AccessDenied"));
                ServerLog.Log(clientIp, "UPLOAD", $"AccessDenied user={account.Username}");
                return; 
            }

            var hdrParts = header.Split('|');
            if (hdrParts.Length < 3)
            {
                stream.Write(Encoding.UTF8.GetBytes("ERR|InvalidHeader"), 0, Encoding.UTF8.GetByteCount("ERR|InvalidHeader"));
                ServerLog.Log(clientIp, "UPLOAD", $"InvalidHeader user={account.Username}");
                return;
            }

            string rel = hdrParts[1].Trim();
            if (!long.TryParse(hdrParts[2], out long length) || length < 0)
            {
                stream.Write(Encoding.UTF8.GetBytes("ERR|InvalidLength"), 0, Encoding.UTF8.GetByteCount("ERR|InvalidLength"));
                ServerLog.Log(clientIp, "UPLOAD", $"InvalidLength user={account.Username} len={hdrParts[2]}");
                return;
            }

            rel = rel.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
            string targetFull = Path.GetFullPath(Path.Combine(userRootFull, rel));

            string userRootFullAbs = Path.GetFullPath(userRootFull);
            string userRootNormalized = userRootFullAbs.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string targetNormalized = targetFull.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            if (!targetNormalized.Equals(userRootNormalized, StringComparison.OrdinalIgnoreCase) &&
                !targetNormalized.StartsWith(userRootNormalized + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                stream.Write(Encoding.UTF8.GetBytes("ERR|AccessDenied"), 0, Encoding.UTF8.GetByteCount("ERR|AccessDenied"));
                ServerLog.Log(clientIp, "UPLOAD", $"AccessDenied path={rel} user={account.Username}");
                return;
            }

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(targetFull) ?? userRootFull);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }

            stream.Write(Encoding.UTF8.GetBytes("READY"), 0, 5);

            try
            {
                using (var fs = new FileStream(targetFull, FileMode.Create, FileAccess.Write))
                {
                    long remaining = length;
                    while (remaining > 0)
                    {
                        int read = stream.Read(buffer, 0, (int)Math.Min(buffer.Length, remaining));
                        if (read <= 0) throw new IOException("Connection closed during upload");
                        fs.Write(buffer, 0, read);
                        remaining -= read;
                    }
                }
                stream.Write(Encoding.UTF8.GetBytes("OK"), 0, 2);
                ServerLog.Log(clientIp, "UPLOAD", $"Saved {rel} ({length} bytes) user={account.Username}");
            }
            catch (Exception ex)
            {
                var em = $"ERR|{ex.Message}";
                var b = Encoding.UTF8.GetBytes(em);
                stream.Write(b, 0, b.Length);
                ServerLog.Log(clientIp, "UPLOAD", $"Error: {ex.Message} user={account.Username}");
            }
        }

        private static void HandleDownload(string relRaw, NetworkStream stream, UserAccount account, string userRootFull, byte[] buffer, string clientIp)
        {
            if (!HasPermission(account.Permission, 'R'))
            {
                stream.Write(Encoding.UTF8.GetBytes("ERR|AccessDenied"), 0, Encoding.UTF8.GetByteCount("ERR|AccessDenied"));
                ServerLog.Log(clientIp, "DOWNLOAD", $"AccessDenied user={account.Username}");
                return;
            }

            string rel = relRaw.Trim().Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
            string targetFull = Path.GetFullPath(Path.Combine(userRootFull, rel));

            string userRootFullAbs = Path.GetFullPath(userRootFull);
            string userRootNormalized = userRootFullAbs.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string targetNormalized = targetFull.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            if (!targetNormalized.Equals(userRootNormalized, StringComparison.OrdinalIgnoreCase) &&
                !targetNormalized.StartsWith(userRootNormalized + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                stream.Write(Encoding.UTF8.GetBytes("ERR|AccessDenied"), 0, Encoding.UTF8.GetByteCount("ERR|AccessDenied"));
                ServerLog.Log(clientIp, "DOWNLOAD", $"AccessDenied path={rel} user={account.Username}");
                return;
            }

            if (!File.Exists(targetFull))
            {
                stream.Write(Encoding.UTF8.GetBytes("ERR|NotFound"), 0, Encoding.UTF8.GetByteCount("ERR|NotFound"));
                ServerLog.Log(clientIp, "DOWNLOAD", $"NotFound {rel} user={account.Username}");
                return;
            }

            try
            {
                FileInfo fi = new FileInfo(targetFull);
                long len = fi.Length;
                string hdr = $"DOWNRESP|{len}\n";
                byte[] hdrb = Encoding.UTF8.GetBytes(hdr);
                stream.Write(hdrb, 0, hdrb.Length);

                using (var fs = new FileStream(targetFull, FileMode.Open, FileAccess.Read))
                {
                    int read;
                    while ((read = fs.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        stream.Write(buffer, 0, read);
                    }
                }
                ServerLog.Log(clientIp, "DOWNLOAD", $"Sent {rel} ({len} bytes) user={account.Username}");
            }
            catch (Exception ex)
            {
                var em = $"ERR|{ex.Message}";
                var b = Encoding.UTF8.GetBytes(em);
                stream.Write(b, 0, b.Length);
                ServerLog.Log(clientIp, "DOWNLOAD", $"Error: {ex.Message} user={account.Username}");
            }
        }
    }
}
