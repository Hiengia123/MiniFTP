using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Diagnostics;

namespace MiniFTP_Server
{
    public class ServerListener
    {
        private readonly AccountService accountService;
        private readonly string shareRoot;
        private TcpListener? listener;
        private Thread? listenThread;
        private volatile bool running;

        public bool IsRunning => running;

        public ServerListener(AccountService accountService, string shareRoot)
        {
            this.accountService = accountService;
            this.shareRoot = shareRoot;
        }

        public bool Start(int port)
        {
            try
            {
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                running = true;
                listenThread = new Thread(ListenLoop) { IsBackground = true };
                listenThread.Start();
                ServerLog.Log("Server", "ListenerStart", $"Listening on port {port}");
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                Stop();
                return false;
            }
        }

        public void Stop()
        {
            try
            {
                running = false;
                listener?.Stop();
                try { listenThread?.Join(500); } catch { }
                ServerLog.Log("Server", "ListenerStop", "Stopped listening");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
            finally
            {
                listener = null;
                listenThread = null;
            }
        }

        private void ListenLoop()
        {
            try
            {
                while (running)
                {
                    if (listener == null) break;

                    if (listener.Pending())
                    {
                        TcpClient client = listener.AcceptTcpClient();

                        // log the incoming connection
                        string remote = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";
                        ServerLog.Log(remote, "Connect", "Accepted");

                        var sessionParams = new ClientSession.SessionParams
                        {
                            Client = client,
                            Accounts = accountService.Accounts,
                            ShareRoot = shareRoot
                        };
                        var t = new Thread(ClientSession.HandleClient) { IsBackground = true };
                        t.Start(sessionParams);
                    }
                    Thread.Sleep(100);
                }
            }
            catch (SocketException ex)
            {
                // Occurs on Stop() - ignore mostly
                Debug.WriteLine(ex);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }
    }
}
