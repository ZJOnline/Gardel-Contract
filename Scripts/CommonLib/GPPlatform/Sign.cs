using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Security;
using System.Security.Cryptography;
using System.Text;

namespace GPPlatform
{
    public class Sign
    {
        public static string CreateSign(string src)
        {
            //var salting = Salting(src);
            //var md5 = GetMD5HashString(salting);
            var md5 = GetMD5HashString(src);
            return md5;
        }

        private static MD5 md5 = MD5.Create();

        private static string GetMD5HashString(string sourceStr)
        {
            return GetMD5HashString(Encoding.UTF8, sourceStr);
        }

        private static string GetMD5HashString(Encoding encode, string sourceStr)
        {
            var sb = new StringBuilder();

            byte[] source = md5.ComputeHash(encode.GetBytes(sourceStr));
            for (int i = 0; i < source.Length; i++)
            {
                sb.Append(source[i].ToString("x2"));
            }

            return sb.ToString();
        }

        private static string Salting(string src)
        {
            var asciiEncoding = new ASCIIEncoding();

            byte ascStartIndex = 65; // A
            byte ascEndIndx = 90; // Z

            var stringBuilder = new StringBuilder();
            for (var i = 0; i < src.Length; i++)
            {
                var saltingCharIndex = ascStartIndex + i;
                var t = saltingCharIndex <= ascEndIndx
                    ? asciiEncoding.GetString(new[] {(byte) saltingCharIndex}) + src.Substring(i, 1)
                    : src.Substring(i, 1);

                stringBuilder.Append(t);
            }

            return stringBuilder.ToString();
        }

        public static string CreateSing_SHA256(string src)
        {
            string ret = "";
            SHA256 mySHA256 = SHA256.Create();
            byte[] array = mySHA256.ComputeHash(Encoding.Default.GetBytes(src));
            for (int i = 0; i < array.Length; i++)
            {
                ret += string.Format("{0:X2}", array[i]);
            }
            return ret.ToLower();
        }
    }
}