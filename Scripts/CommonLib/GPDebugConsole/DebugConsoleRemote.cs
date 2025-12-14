using IngameDebugConsole;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

namespace GPCommon
{
    public static class DebugConsoleRemote
    {
        [Serializable]
        public class Message
        {
            public string appName;
            public string deviceInfo;
            public string launchTime;
            public string loginStr;
            public string log;
        }

        public static bool Enabled;

        public static string LaunchTime;
        public static string DeviceInfo;
        private static string _appName;

        private static IPEndPoint _remote;
        private const int ServerPort = 32979;
        private static UdpClient _udpClient;

        public static void Connect(string ip, string appName = "default", Action<bool, string> callback = null)
        {
            if (Enabled)
                return;

            Debug.Log("RemoteDebugConsoleSetup start");

            // deviceName can only be called from main thread.
            DeviceInfo = $"{SystemInfo.deviceName}_{SystemInfo.deviceUniqueIdentifier.LastStr(3)}";

            var thread = new Thread(() =>
            {
                try
                {
                    LaunchTime = DateTimeUtils.DefaultNowDateTimeStr;

                    _appName = appName;
                    _udpClient = new UdpClient(0) { Client = { SendTimeout = 2000, ReceiveTimeout = 2000 } };
                    _remote = new IPEndPoint(IPAddress.Parse(ip), ServerPort);

                    var loginStr = RandomUtils.RandomStr(8);

                    SendLogin(loginStr);

                    var receivedData = _udpClient.Receive(ref _remote);

                    var keyHash =
                        CommonUtils.ComputeHash(Encoding.UTF8.GetBytes(loginStr +
                                                                       "xEdyaR+b0BE4yK3dy5yC0JDe7b8GV2lJ5dHl05cChFVEcSl2LI+EkJEKNblXK3Mi"));

                    var isOk = Encoding.UTF8.GetString(receivedData) == keyHash;

                    if (isOk)
                    {
                        Enabled = true;

                        MainThreadSynchronizer.Dispatch(() =>
                        {
                            callback?.Invoke(true, "RemoteDebugConsoleSetup success");
                        });
                    }
                    else
                    {
                        MainThreadSynchronizer.Dispatch(() =>
                        {
                            callback?.Invoke(false, $"RemoteDebugConsoleSetup failed");
                            Uninstall();
                        });
                    }
                }
                catch (Exception e)
                {
                    MainThreadSynchronizer.Dispatch(() =>
                    {
                        callback?.Invoke(false, $"RemoteDebugConsoleSetup Exception\n{e}");
                        Uninstall();
                    });
                }
            });

            thread.Start();
        }

        public static void Uninstall()
        {
            _udpClient.Close();
            Enabled = false;
        }

        public static void SendLog(string log)
        {
            SendToRemote(new Message()
            {
                appName = _appName,
                deviceInfo = DeviceInfo,
                launchTime = LaunchTime,
                log = log,
            });
        }

        private static void SendLogin(string loginStr)
        {
            SendToRemote(new Message()
            {
                appName = _appName,
                deviceInfo = DeviceInfo,
                launchTime = LaunchTime,
                loginStr = loginStr
            });
        }

        private static void SendToRemote(Message message)
        {
            var data = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(message));
            _udpClient.SendAsync(data, data.Length, _remote);
        }
    }
}