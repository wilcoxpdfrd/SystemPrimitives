using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;

using STUN;

namespace AllVerge.SystemPrimitives.Net
{
    public class IPUtility
    {
        private static readonly IPEndPoint DefaultLoopbackEndpoint = new IPEndPoint(IPAddress.Loopback, port: 0);

        public static int GetAvailablePort()
        {
            using (var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
            {
                socket.Bind(DefaultLoopbackEndpoint);
                return ((IPEndPoint)socket.LocalEndPoint).Port;
            }
        }

        public static IPEndPoint GetPublicEgressIPEndPoint()
        {
            IPEndPoint stunEndPoint = GetIPEndpoint("stun.12connect.com", 3478);

            STUNClient.ReceiveTimeout = 500;
            STUNQueryResult queryResult = STUNClient.Query(stunEndPoint, STUNQueryType.ExactNAT, true);

            if (queryResult.QueryError != STUNQueryError.Success)
                throw new Exception("Query Error: " + queryResult.QueryError.ToString());

            return queryResult.PublicEndPoint;
        }

        public static IPEndPoint GetIPEndpoint(Uri uri)
        {
            return GetIPEndpoint(uri.Host, uri.Port);
        }

        public static IPEndPoint GetIPEndpoint(string host, int port)
        {
            IPAddress iPAddress = GetIPv4Address(host);

            return new IPEndPoint(iPAddress, port);
        }

        public static IPAddress GetIPv4Address(string hostNameOrAddress)
        {
            return (Dns.GetHostAddresses(hostNameOrAddress).Where(i => i.AddressFamily == AddressFamily.InterNetwork).FirstOrDefault());
        }
    }
}
