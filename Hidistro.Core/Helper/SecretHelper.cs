namespace Hidistro.Core.Helper
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

    public class SecretHelper
    {
        private static string strPublicKey = "YwCTybgc8CuumH7phrpXdsQ7kE7yYuED";

        public static string AESDecrypt(string toDecrypt)
        {
            string str;
            if (string.IsNullOrEmpty(toDecrypt.Trim()))
            {
                str = string.Empty;
            }
            else
            {
                byte[] bytes = Encoding.UTF8.GetBytes(strPublicKey);
                byte[] inputBuffer = Convert.FromBase64String(toDecrypt);
                RijndaelManaged managed1 = new RijndaelManaged();
                managed1.Key = bytes;
                managed1.Mode = CipherMode.ECB;
                managed1.Padding = PaddingMode.PKCS7;
                byte[] buffer3 = managed1.CreateDecryptor().TransformFinalBlock(inputBuffer, 0, inputBuffer.Length);
                str = Encoding.UTF8.GetString(buffer3);
            }
            return str;
        }

        public static string AESEncrypt(string toEncrypt)
        {
            string str;
            if (string.IsNullOrEmpty(toEncrypt.Trim()))
            {
                str = string.Empty;
            }
            else
            {
                byte[] bytes = Encoding.UTF8.GetBytes(strPublicKey);
                byte[] inputBuffer = Encoding.UTF8.GetBytes(toEncrypt);
                RijndaelManaged managed1 = new RijndaelManaged();
                managed1.Key = bytes;
                managed1.Mode = CipherMode.ECB;
                managed1.Padding = PaddingMode.PKCS7;
                byte[] inArray = managed1.CreateEncryptor().TransformFinalBlock(inputBuffer, 0, inputBuffer.Length);
                str = Convert.ToBase64String(inArray, 0, inArray.Length);
            }
            return str;
        }
    }
}
