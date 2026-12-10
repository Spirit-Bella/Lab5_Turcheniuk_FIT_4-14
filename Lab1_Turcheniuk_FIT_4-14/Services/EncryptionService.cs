using System.Text;

namespace Lab1_Turcheniuk_FIT_4_14.Services
{
    public class EncryptionService
    {
        public string Encrypt(string text)
        {
            return Convert.ToBase64String(
                Encoding.UTF8.GetBytes(text));
        }

        public string Decrypt(string encryptedText)
        {
            try
            {
                return Encoding.UTF8.GetString(
                    Convert.FromBase64String(encryptedText));
            }
            catch
            {
                return encryptedText;
            }
        }
    }
}
