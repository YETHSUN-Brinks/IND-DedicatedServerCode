using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography;
using System.Configuration;

public static class EncryptionHelper
{
    private static readonly string Key = ConfigurationSettings.AppSettings["EncryptionKey"];
    private static readonly string IV = ConfigurationSettings.AppSettings["EncryptionIV"];

    public static string Encrypt(string plainText)
    {
        try
        {
            byte[] key = Convert.FromBase64String(Key);
            byte[] iv = Convert.FromBase64String(IV);

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;
                aesAlg.IV = iv;
                aesAlg.Mode = CipherMode.CBC;
                aesAlg.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        byte[] plaintextBytes = Encoding.UTF8.GetBytes(plainText);
                        csEncrypt.Write(plaintextBytes, 0, plaintextBytes.Length);
                        csEncrypt.FlushFinalBlock();
                    }
                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }
        catch (Exception ex)
        {
            // Log the exception
            Console.WriteLine($"Encryption error: {ex.Message}");
            throw;
        }
    }

    public static string Decrypt(string cipherText)
    {
        try
        {
            byte[] key = Convert.FromBase64String(Key);
            byte[] iv = Convert.FromBase64String(IV);
            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;
                aesAlg.IV = iv;
                aesAlg.Mode = CipherMode.CBC;
                aesAlg.Padding = PaddingMode.PKCS7;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(cipherBytes))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }
        catch (CryptographicException ex)
        {
            // Log the specific cryptographic exception
            Console.WriteLine($"Decryption error: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            // Log other exceptions
            Console.WriteLine($"Decryption error: {ex.Message}");
            throw;
        }
    }
}
