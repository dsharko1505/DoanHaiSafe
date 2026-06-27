using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Linq;
using System.IO;
using System.Text;

namespace SystemControl.Connect
{
    public static class Encode
    {
        public static string GetMd5Hash(string input)
        {
            //MD5 md5Hash = MD5.Create();
            //// Convert the input string to a byte array and compute the hash.
            //byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            //// Create a new Stringbuilder to collect the bytes
            //// and create a string.
            //StringBuilder sBuilder = new StringBuilder();

            //// Loop through each byte of the hashed data 
            //// and format each one as a hexadecimal string.
            //for (int i = 0; i < data.Length; i++)
            //{
            //    sBuilder.Append(data[i].ToString("x2"));
            //}
            // Return the hexadecimal string.
            //return sBuilder.ToString();
            return input;
        }

        private static readonly byte[] _key = { 0x00, 0x01, 0x02, 0x03, 0x00, 0x01, 0x02, 0x03, 0x00, 0x01, 0x02, 0x03, 0x00, 0x01, 0x02, 0x03 };
        private static readonly byte[] _iV = { 0x10, 0x11, 0x12, 0x13, 0x10, 0x11, 0x12, 0x13, 0x10, 0x11, 0x12, 0x13, 0x10, 0x11, 0x12, 0x13 };

        public static string Encrypt(string inputText)
        {
            string _encryptString = string.Empty;
            if (string.IsNullOrEmpty(inputText))
                return string.Empty;
            else
            {
                ASCIIEncoding textConverter = new ASCIIEncoding();
                RijndaelManaged myRijndael = new RijndaelManaged();

                ICryptoTransform encryptor = myRijndael.CreateEncryptor(_key, _iV);
                MemoryStream msEncrypt = new MemoryStream();
                CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write);
                byte[] toEncrypt = textConverter.GetBytes(inputText);
                csEncrypt.Write(toEncrypt, 0, toEncrypt.Length);
                csEncrypt.FlushFinalBlock();
                _encryptString = Convert.ToBase64String(msEncrypt.ToArray()).Replace(" ", "+");
                return _encryptString;
            }

            //return inputText;
        }

        public static string Decrypt(string inputText)
        {
            string text = inputText;
            try
            {
                if (string.IsNullOrEmpty(inputText))
                    return string.Empty;
                else
                {
                    inputText = inputText.Replace(" ", "+");

                    byte[] encrypted = Convert.FromBase64String(inputText);
                    ASCIIEncoding textConverter = new ASCIIEncoding();
                    RijndaelManaged myRijndael = new RijndaelManaged();

                    ICryptoTransform decryptor = myRijndael.CreateDecryptor(_key, _iV);
                    MemoryStream msDecrypt = new MemoryStream(encrypted);
                    CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
                    byte[] fromEncrypt = new byte[encrypted.Length];
                    csDecrypt.Read(fromEncrypt, 0, fromEncrypt.Length);
                    return textConverter.GetString(fromEncrypt).TrimEnd('\x0');
                }
            }
            catch (FormatException)
            {
                return "";
            }
            catch (Exception ex)
            {
                return text;
            }

            //return inputText;
        } 
    }
}
