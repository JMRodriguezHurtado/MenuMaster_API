using System.Collections;
using System.Security.Cryptography;
using System.Text;

namespace GSUPAXRADARMainMenu.Core.Services
{
    public class DecryptAES
    {
        public string Decrypt(string aesKeyBase64, string hmacKeyBase64, string valorCifrado)
        {
            try
            {
                byte[] aesKeyBytes = Convert.FromBase64String(aesKeyBase64);
                byte[] hmacKeyBytes = Convert.FromBase64String(hmacKeyBase64);
                int hmacLength = ObtenerHMACLength(hmacKeyBytes);
                byte[] valorCifradoBytes = Convert.FromBase64String(valorCifrado);
                int ivLength = 16;

                if (valorCifradoBytes.Length < ivLength + hmacLength)
                {
                    throw new ArgumentException("El valor cifrado no es válido.");
                }

                byte[] iv = new byte[ivLength];
                Array.Copy(valorCifradoBytes, 0, iv, 0, iv.Length);

                byte[] cipherText = new byte[valorCifradoBytes.Length - ivLength - hmacLength];
                Array.Copy(valorCifradoBytes, ivLength, cipherText, 0, cipherText.Length);

                byte[] hmacInput = ConcatenateBytes(iv, cipherText);

                byte[] receivedHmac = new byte[hmacLength];
                Array.Copy(valorCifradoBytes, ivLength + cipherText.Length, receivedHmac, 0, hmacLength);

                byte[] computedHmac = GenerarHMAC(hmacKeyBytes, hmacInput);

                if (StructuralComparisons.StructuralEqualityComparer.Equals(computedHmac, receivedHmac))
                {
                    using (Aes aesAlg = Aes.Create())
                    {
                        aesAlg.Key = aesKeyBytes;
                        aesAlg.IV = iv;

                        using (ICryptoTransform decryptor = aesAlg.CreateDecryptor())
                        {
                            byte[] decryptedBytes = decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
                            return Encoding.UTF8.GetString(decryptedBytes);
                        }
                    }
                }
                return valorCifrado;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        private static int ObtenerHMACLength(byte[] key)
        {
            using (HMACSHA256 hmacAlg = new HMACSHA256(key))
            {
                return hmacAlg.HashSize / 8; // Tamaño del hash en bytes
            }
        }

        private static byte[] ConcatenateBytes(byte[] array1, byte[] array2)
        {
            byte[] result = new byte[array1.Length + array2.Length];
            Array.Copy(array1, result, array1.Length);
            Array.Copy(array2, 0, result, array1.Length, array2.Length);
            return result;
        }

        private static byte[] GenerarHMAC(byte[] key, byte[] input)
        {
            using (HMACSHA256 hmacAlg = new HMACSHA256(key))
            {
                return hmacAlg.ComputeHash(input);
            }
        }

    }
}