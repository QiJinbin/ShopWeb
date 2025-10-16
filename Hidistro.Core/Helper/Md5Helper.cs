namespace Hidistro.Core.Helper
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

    public class Md5Helper
    {
        public static string Encrypt(string str, int code)
        {
            string str2 = string.Empty;
            if (code == 0x10)
            {
                str2 = Hash(str).Substring(8, 0x10);
            }
            if (code == 0x20)
            {
                str2 = Hash(str);
            }
            return str2;
        }

        public static string GetJsMd5(string inputString)
        {
            string str;
            using (MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider())
            {
                StringBuilder builder = new StringBuilder();
                byte[] buffer3 = provider.ComputeHash(Encoding.UTF8.GetBytes(inputString));
                int index = 0;
                while (true)
                {
                    if (index >= buffer3.Length)
                    {
                        str = builder.ToString();
                        break;
                    }
                    byte num2 = buffer3[index];
                    builder.AppendFormat("{0:x2}", num2);
                    index++;
                }
            }
            return str;
        }

        public static string Hash(string input)
        {
            byte[] buffer = new MD5CryptoServiceProvider().ComputeHash(Encoding.Default.GetBytes(input));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < buffer.Length; i++)
            {
                builder.Append(buffer[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }
}
