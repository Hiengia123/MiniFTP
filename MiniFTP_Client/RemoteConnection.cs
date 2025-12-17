using System;
using System.Net.Sockets;
using System.Text;

namespace MiniFTP_Client
{
    internal class RemoteConnection
    {
        public TcpClient Client { get; private set; }
        public NetworkStream Stream { get; private set; }

        public string AssignedRootName { get; private set; } = string.Empty;
        public string Permissions { get; private set; } = string.Empty;

        public bool Connected => Client != null && Client.Connected && Stream != null;

        // Connects and performs LOGIN. Returns true on success, false + error text otherwise.
        public bool Connect(string host, int port, string user, string pass, out string error)
        {
            error = string.Empty;
            try
            {
                Client = new TcpClient();
                Client.Connect(host, port);
                Stream = Client.GetStream();

                string loginMsg = $"LOGIN|{user}|{pass}";
                byte[] msg = Encoding.UTF8.GetBytes(loginMsg);
                Stream.Write(msg, 0, msg.Length);

                byte[] buffer = new byte[8192];
                int bytes = Stream.Read(buffer, 0, buffer.Length);
                if (bytes <= 0) { error = "No response from server."; return false; }

                string response = Encoding.UTF8.GetString(buffer, 0, bytes);
                if (response.StartsWith("OK"))
                {
                    var parts = response.Split('|');
                    AssignedRootName = parts.Length > 1 ? parts[1] : user;
                    Permissions = parts.Length > 2 ? parts[2] : string.Empty;
                    return true;
                }
                else
                {
                    error = response;
                    Disconnect();
                    return false;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                Disconnect();
                return false;
            }
        }

        public void Disconnect()
        {
            try
            {
                Stream?.Close();
            }
            catch { }
            try
            {
                Client?.Close();
            }
            catch { }

            Stream = null;
            Client = null;
            AssignedRootName = string.Empty;
            Permissions = string.Empty;
        }

        public bool HasPermission(char flag)
        {
            if (string.IsNullOrEmpty(Permissions)) return false;
            return Permissions.IndexOf(flag) >= 0;
        }
    }
}
