using System;
using System.Net;

namespace IMModel
{
	public static class NetworkHelper
	{
		public static IPEndPoint ToIPEndPoint(string host, int port)
		{
            if (!IsIP(host))
                host = Domain2Ip(host);
            return new IPEndPoint(IPAddress.Parse(host), port);
		}

		public static IPEndPoint ToIPEndPoint(string address)
		{
			int index = address.LastIndexOf(':');
			string host = address.Substring(0, index);
			string p = address.Substring(index + 1);
			int port = int.Parse(p);
			return ToIPEndPoint(host, port);
		}
        //域名转IP
        public static string Domain2Ip(string str)
        {
            string _return = "";
            try
            {
                IPHostEntry hostinfo = Dns.GetHostEntry(str);
                IPAddress[] aryIP = hostinfo.AddressList;
                _return = aryIP[0].ToString();

            }
            catch (Exception e)
            {
                _return = e.Message;
            }
            return _return;
        }
        //判断是ip还是域名
        public static bool IsIP(string ip)
        {
            return IPAddress.TryParse(ip, out IPAddress ipAddress);
        }
        
    }
}
