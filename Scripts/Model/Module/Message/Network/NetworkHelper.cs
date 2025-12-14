using System.Net;
using UnityEngine;

namespace ETModel
{
    public static class NetworkHelper
    {
        public static IPEndPoint ToIPEndPoint(string host, int port)
        {
            string first = host[0].ToString();
            if (int.TryParse(first, out int result))
            {
                return new IPEndPoint(IPAddress.Parse(host), port);
            }
            else
            {
                IPHostEntry hostinfo = Dns.GetHostEntry(host);
                IPAddress[] aryIP = hostinfo.AddressList;
                IPAddress address = aryIP[0];
                return new IPEndPoint(address, port);
            }
        }

        public static IPEndPoint ToIPEndPoint(string address)
        {
            int index = address.LastIndexOf(':');
            string host = address.Substring(0, index);
            string p = address.Substring(index + 1);
            int port = int.Parse(p);
            return ToIPEndPoint(host, port);
        }

        public static string UrlStrToIpStr(string url)
        {
            var newStr = url.Replace("https://", "").Replace("http://", "");
            var indexOf = newStr.LastIndexOf("/");
            var domain = newStr;
            if (indexOf > 0)
            {
                domain = newStr.Substring(0, indexOf);
            }
            indexOf = domain.LastIndexOf(":");
            if (indexOf > 0)
            {
                domain = domain.Substring(0, indexOf);
            }
            Debug.Log($"domain===>{domain}");

            if(IMModel.NetworkHelper.IsIP(domain))
            {
                Debug.Log($"domain===>{1111111}");
                return domain;
            }
            else
            {
                Debug.Log($"domain===>{22222222}");
                return IMModel.NetworkHelper.Domain2Ip(domain);
            }
        }
    }
}
