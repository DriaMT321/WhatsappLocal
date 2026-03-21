namespace WhatsAppLocal
{
    using System;
    using System.IO;
    using System.Security.Cryptography;
    using System.Text;

    public static class CryptoHelper
    {
        // Deriva una clave de 32 bytes (256 bits) a partir de cualquier string
        private static byte[] GetKey(string sharedSecret)
        {
            using (var sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(Encoding.UTF8.GetBytes(sharedSecret));
            }
        }

        public static byte[] Encrypt(string plainText, string sharedSecret)
        {
            if (string.IsNullOrEmpty(plainText)) return new byte[0];

            using (Aes aes = Aes.Create())
            {
                aes.Key = GetKey(sharedSecret);
                aes.GenerateIV();

                using (MemoryStream ms = new MemoryStream())
                {
                    // Guardamos el IV al principio del stream
                    ms.Write(aes.IV, 0, aes.IV.Length);

                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                        cs.Write(plainBytes, 0, plainBytes.Length);
                        cs.FlushFinalBlock();
                    }

                    return ms.ToArray();
                }
            }
        }

        public static string Decrypt(byte[] cipherData, string sharedSecret)
        {
            if (cipherData == null || cipherData.Length < 16) return string.Empty;

            using (Aes aes = Aes.Create())
            {
                aes.Key = GetKey(sharedSecret);
                byte[] iv = new byte[16];
                Array.Copy(cipherData, 0, iv, 0, 16);
                aes.IV = iv;

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherData, 16, cipherData.Length - 16);
                        cs.FlushFinalBlock();
                    }

                    return Encoding.UTF8.GetString(ms.ToArray());
                }
            }
        }
    }
}
