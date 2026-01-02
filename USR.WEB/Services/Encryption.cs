using System;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;

namespace USR.Web.Services
{

    public static class Encryption
    {
       public static string EncryptString(string Message)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(Message);
            Message =  System.Convert.ToBase64String(plainTextBytes);
     
            string Passphrase =  "CEDGESIXTY";
            if (Message != "")
            {
                byte[] Results;
                System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();
                MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
                byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(Passphrase));
                TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider { Key = TDESKey, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 };
                byte[] DataToEncrypt = UTF8.GetBytes(Message);
                try
                {
                    ICryptoTransform Encryptor = TDESAlgorithm.CreateEncryptor();
                    Results = Encryptor.TransformFinalBlock(DataToEncrypt, 0, DataToEncrypt.Length);
                }
                finally
                {
                    TDESAlgorithm.Clear();
                    HashProvider.Clear();
                }
                 var converted = Convert.ToBase64String(Results).Replace("/", "_").Replace("+", ".");
                 return converted;
               
            }
            return "";
        }
       public static string EncryptInt(int id)
       {
           var message = id.ToString();
           var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(message);
           message = System.Convert.ToBase64String(plainTextBytes);

           string passPhrase = "CEDGESIXTY";
           if (message != "")
           {
               byte[] results;
               System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();
               MD5CryptoServiceProvider hashProvider = new MD5CryptoServiceProvider();
               byte[] tdesKey = hashProvider.ComputeHash(UTF8.GetBytes(passPhrase));
               TripleDESCryptoServiceProvider tdesAlgorithm = new TripleDESCryptoServiceProvider { Key = tdesKey, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 };
               byte[] dataToEncrypt = UTF8.GetBytes(message);
               try
               {
                   ICryptoTransform Encryptor = tdesAlgorithm.CreateEncryptor();
                   results = Encryptor.TransformFinalBlock(dataToEncrypt, 0, dataToEncrypt.Length);
               }
               finally
               {
                   tdesAlgorithm.Clear();
                   hashProvider.Clear();
               }
               var converted = Convert.ToBase64String(results).Replace("/", "_").Replace("+", ".");
               return converted;

           }
           return "";
       }

        public static int DecryptString(string Message)
        {
            Message = Message.Replace("_", "/").Replace(".", "+");
            try
            {
                string Passphrase = "CEDGESIXTY";
                if (Message != "")
                {
                    byte[] Results;
                    System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();
                    MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
                    byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(Passphrase));
                    TripleDESCryptoServiceProvider TDESAlgorithm =
                        new TripleDESCryptoServiceProvider
                        {
                            Key = TDESKey,
                            Mode = CipherMode.ECB,
                            Padding = PaddingMode.PKCS7
                        };
                    byte[] DataToDecrypt = Convert.FromBase64String(Message);
                    try
                    {
                        ICryptoTransform Decryptor = TDESAlgorithm.CreateDecryptor();
                        Results = Decryptor.TransformFinalBlock(DataToDecrypt, 0, DataToDecrypt.Length);
                    }
                    finally
                    {
                        TDESAlgorithm.Clear();
                        HashProvider.Clear();
                    }

                    var base64EncodedBytes = System.Convert.FromBase64String(UTF8.GetString(Results));

                    return int.Parse(Encoding.UTF8.GetString(base64EncodedBytes)) ;

                    //  return UTF8.GetString(Results);
                }
                return 0;
            }
            catch
            {
                return 0;
            }
        }

    }

}