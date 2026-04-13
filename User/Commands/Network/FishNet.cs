#if FISHNET
using System;
using System.Linq;
using FishNet;
using FishNet.Managing;
using FishNet.Transporting;
using FishNet.Managing.Server;
using FishNet.Managing.Client;
using FishNet.Connection;
using UnityEngine;
using HOxxConsole.Commands;
using HOxxConsole.Utility;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class FishNetCmd
        {
            [Flags]
            public enum ConnType
            {
                Offline = 0,
                Client = 1 << 0,
                Server = 1 << 1,
                Host = Client | Server,
            }
            
            private static NetworkManager NM => InstanceFinder.NetworkManager;
            
            private static ConnType ConnectionType => NM.IsOffline switch
            {
                false when NM.IsHostStarted => ConnType.Host,
                false when NM.IsServerOnlyStarted => ConnType.Server,
                false when NM.IsClientOnlyStarted => ConnType.Client,
                _ => ConnType.Offline,
            };
            
            #region Helpers
            
            private static bool EnsureClient(out string error)
            {
                if ((ConnectionType & ConnType.Client) == 0)
                {
                    error = "Client is not active";
                    return false;
                }

                error = null;
                return true;
            }
            
            private static bool EnsureServer(out string error)
            {
                if ((ConnectionType & ConnType.Server) == 0)
                {
                    error = "Server is not active";
                    return false;
                }

                error = null;
                return true;
            }

            #endregion
            
            #region Status
            
            [ConsoleCommand("net.status", "Network session info")]
            public static string Status()
            {
                var t = NM.TransportManager.Transport;
                if (!t)
                {
                    return "No transport or NetworkManager found";
                }
                
                var connection = ValueStr(ConnectionType.ToString());
                var transport = ValueStr(NM.TransportManager.Transport.GetType().Name);
                var port = ValueStr(t.GetPort());
                var clients = ValueStr(NM.ServerManager?.Clients?.Count ?? 0);

                return $"{ValueKeyStr("Connection")}: {connection}\n" +
                       $"{ValueKeyStr("Transport")}: {transport}\n" +
                       $"{ValueKeyStr("Port")}: {port}\n" +
                       $"{ValueKeyStr("Clients")}: {clients}";
            }
            
            #endregion
            
            #region Start / Stop

            [ConsoleCommand("net.start_client", "Start client", CommandCallLevel.Dev)]
            public static string StartClient()
            {
                if ((ConnectionType & ConnType.Client) != 0)
                    return "Client is already running";

                NM.ClientManager.StartConnection();
                
                return "Client started";
            }

            [ConsoleCommand("net.start_server", "Start server", CommandCallLevel.Dev)]
            public static string StartServer()
            {
                if ((ConnectionType & ConnType.Server) != 0)
                    return "Server is already running";

                NM.ServerManager.StartConnection();
                
                return "Server started";
            }
            
            [ConsoleCommand("net.start_host", "Start host (client + server)", CommandCallLevel.Dev)]
            public static string StartHost()
            {
                if (ConnectionType == ConnType.Host)
                    return "Host already running";

                NM.ServerManager.StartConnection();
                NM.ClientManager.StartConnection();
                
                return "Host started (server + client)";
            }

            [ConsoleCommand("net.stop_client", "Stop client", CommandCallLevel.Dev)]
            public static string StopClient()
            {
                if ((ConnectionType & ConnType.Client) == 0)
                    return "Client is not running";

                NM.ClientManager.StopConnection();
                
                return "Client stopped";
            }

            [ConsoleCommand("net.stop_server", "Stop server", CommandCallLevel.Dev)]
            public static string StopServer()
            {
                if ((ConnectionType & ConnType.Server) == 0) 
                    return "Server is not running";

                NM.ServerManager.StopConnection(true);
                
                return "Server stopped";
            }

            [ConsoleCommand("net.disconnect", "Disconnect client and server", CommandCallLevel.Dev)]
            public static string Disconnect()
            {
                NM.ClientManager.StopConnection();
                NM.ServerManager.StopConnection(true);
                
                return "Disconnected all";
            }

            #endregion
            
            #region Data
            
            [ConsoleCommand("net.port", "Get current transport port")]
            public static string Port() 
                => $"Port: {ValueStr(NM.TransportManager.Transport.GetPort())}";
            
            [ConsoleCommand("net.port", "Set transport port", CommandCallLevel.Dev)]
            public static string Port(ushort port)
            {
                var from = NM.TransportManager.Transport.GetPort();
                
                NM.TransportManager.Transport.SetPort(port);
                
                return $"Port changed: {ValueStr(from)} {CHANGE_ARROW} {ValueStr(port)}";
            }
            
            #endregion

            #region Clients
            
            [ConsoleCommand("net.clients", "List all connected clients")]
            public static string Clients()
            {
                if (!EnsureServer(out var err)) return err;
                
                var clients = NM.ServerManager.Clients;
                
                if (clients.Count == 0) return "No clients connected";
                
                return $"<b>Connected {clients.Count} clients:</b>\n" + 
                       string.Join("\n", clients.Select(c => $"- ID: {ValueStr(c.Key)}"));
            }

            // [ConsoleCommand("net.client", "Get info about a client")]
            // public static string ClientInfo(int clientId)
            // {
            //     if (!EnsureServer(out var err)) return err;
            //
            //     if (!NM.ServerManager.Clients.TryGetValue(clientId, out var conn))
            //         return ValueErrStr($"Client {ValueErrStr(clientId.ToString())} not found.");
            //     
            //     return $"Client <b>{ValueStr(clientId)}</b>\n" +
            //            $"  Authenticated: {ValueStr(conn.IsAuthenticated)}\n" +
            //            $"  Active: {ValueStr(conn.IsActive)}\n" +
            //            $"  RTT: {ValueStr(conn.LastPacketTickRtt)} ticks\n" +
            //            $"  Address: {ValueStr(conn.Address)}";
            // }
            
            #endregion
        }
    }
}
#endif