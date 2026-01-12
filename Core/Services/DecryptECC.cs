using System.Text;
using System.Security.Cryptography;

namespace GSUPAXRADARMainMenu.Core.Services
{
    public class DecryptECC
    {
        public string Decrypt(string valorCifrado, string iv, string bobKey)
        {
            try
            {
                byte[] eccIv = Convert.FromBase64String(iv);
                byte[] eccKey = Convert.FromBase64String(bobKey);
                byte[] value = Convert.FromBase64String(valorCifrado);
                using (Aes aes = new AesCryptoServiceProvider())
                {
                    aes.Key = eccKey;
                    aes.IV = eccIv;
                    // Decrypt the message
                    using (MemoryStream plaintext = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(plaintext, aes.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(value, 0, value.Length);
                            cs.Close();
                            string message = Encoding.UTF8.GetString(plaintext.ToArray());
                            return message;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

    }
}