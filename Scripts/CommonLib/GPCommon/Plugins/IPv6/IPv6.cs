// how to check IPv6 network before submit to AppStore
// https://developer.apple.com/library/content/documentation/NetworkingInternetWeb/Conceptual/NetworkingOverview/UnderstandingandPreparingfortheIPv6Transition/UnderstandingandPreparingfortheIPv6Transition.html#//apple_ref/doc/uid/TP40010220-CH213-SW1

#if UNITY_IPHONE && !UNITY_EDITOR

using UnityEngine;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System;

/// <summary>
/// Only for ios ipv6 adapting
/// </summary>
public class IPv6
{
    [DllImport("__Internal")]
    private static extern string getIPv6(string host);

    private static string GetIPv6(string host)
    {
#if UNITY_IPHONE && !UNITY_EDITOR
		return getIPv6 (host);
#else
        return host + "&&ipv4";
#endif
    }

    public static string ConvertHttpformatByIp(string ip)
    {
        AddressFamily addressFamily;
        var result = Convert(ip, out addressFamily);
        return addressFamily == AddressFamily.InterNetworkV6 ? $"[{result}]" : result;
    }

    public static string Convert(string host)
    {
        AddressFamily addressFamily;
        return Convert(host, out addressFamily);
    }

    public static string Convert(string host, out AddressFamily convertedFamily)
    {
        string convertedHost = null;

        if (IsIPAddress(host)) // Just convert ip address
        {
            GetIPType(host, out convertedHost, out convertedFamily);

            if (!string.IsNullOrEmpty(host))
                return convertedHost;
        }
        else
        {
            convertedHost = host;
            convertedFamily = AddressFamily.InterNetwork;
        }

        Debug.Log($"[IPv6]: from {host} convert to {convertedHost}, protocol {convertedFamily}");

        return convertedHost;
    }

    // Get IP type and synthesize IPv6, if needed, for iOS
    private static void GetIPType(string serverIp, out String newServerIp, out AddressFamily IPType)
    {
        IPType = AddressFamily.InterNetwork;
        newServerIp = serverIp;
        try
        {
            var IPv6 = GetIPv6(serverIp);
            if (string.IsNullOrEmpty(IPv6)) return;

            var tmp = Regex.Split(IPv6, "&&");
            if (tmp.Length < 2) return;
            
            var type = tmp[1];
            if (type != "ipv6") return;

            newServerIp = tmp[0];
            IPType = AddressFamily.InterNetworkV6;
        }
        catch (Exception e)
        {
            Debug.LogError($"GetIPv6 error: {e.Message}");
        }
    }

    // Check IP or not
    private static bool IsIPAddress(string data)
    {
        var match = Regex.Match(data, @"\b\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\b");
        return match.Success;
    }
}

#endif