using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace GPCommon
{
    public static class WebUtils
    {
        public class AlwaysAcceptCertificateHandler : CertificateHandler
        {
            protected override bool ValidateCertificate(byte[] certificateData)
            {
                return true;
            }
        }

        public static CertificateHandler Handler = new AlwaysAcceptCertificateHandler();
        public static float RetryInternalInSec = 2f;
        public static float Timeout = 2f;

        public static async Task<byte[]> DownloadFromUrl(string url,
            Action<UnityWebRequestAsyncOperation> onUpdate = null)
        {

            while (true)
            {
                using (var www = UnityWebRequest.Get(url))
                {
                    www.certificateHandler = Handler;

                    var request = www.SendWebRequest();
                    while (!request.isDone)
                    {
                        onUpdate?.Invoke(request);
                        await Awaiters.NextFrame;
                    }

                    if (!www.error.IsNullOrEmpty())
                    {
                        Debug.LogError($"DownloadFromUrl error {www.error} \n{url}");
                    }
                    else
                    {
                        if (www.responseCode == 200)
                        {
                            return www.downloadHandler.data;
                        }
                    }
                }

                await new WaitForSeconds(RetryInternalInSec);
            }
        }
    }
}