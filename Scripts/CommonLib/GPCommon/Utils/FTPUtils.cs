using System;
using System.IO;
using System.Net;

namespace GPCommon
{
    public static class FTPUtils
    {
        public static byte[] Download(string ftpUrl, string savePath = "", string userName = "", string password = "")
        {
            FtpWebRequest request = (FtpWebRequest) WebRequest.Create(new Uri(ftpUrl));
            //request.Proxy = null;

            request.UsePassive = true;
            request.UseBinary = true;
            request.KeepAlive = true;
            request.Proxy = null; // Ignore proxy
            
            //If username or password is NOT null then use Credential
            if (!string.IsNullOrEmpty(userName) || !string.IsNullOrEmpty(password))
            {
                request.Credentials = new NetworkCredential(userName, password);
            }

            request.Method = WebRequestMethods.Ftp.DownloadFile;

            //If savePath is NOT null, we want to save the file to path
            //If path is null, we just want to return the file as array
            if (!string.IsNullOrEmpty(savePath))
            {
                DownloadAndSave(request.GetResponse(), savePath);
                return null;
            }
            else
            {
                return DownloadAsbyteArray(request.GetResponse());
            }
        }

        static byte[] DownloadAsbyteArray(WebResponse request)
        {
            using (Stream input = request.GetResponseStream())
            {
                byte[] buffer = new byte[16 * 1024];
                using (MemoryStream ms = new MemoryStream())
                {
                    int read;
                    while (input.CanRead && (read = input.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        ms.Write(buffer, 0, read);
                    }

                    return ms.ToArray();
                }
            }
        }

        static void DownloadAndSave(WebResponse request, string savePath)
        {
            Stream reader = request.GetResponseStream();

            //Create Directory if it does not exist
            if (!Directory.Exists(Path.GetDirectoryName(savePath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(savePath));
            }

            FileStream fileStream = new FileStream(savePath, FileMode.Create);


            int bytesRead = 0;
            byte[] buffer = new byte[2048];

            while (true)
            {
                bytesRead = reader.Read(buffer, 0, buffer.Length);

                if (bytesRead == 0)
                    break;

                fileStream.Write(buffer, 0, bytesRead);
            }

            fileStream.Close();
        }
    }
}