using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace MyLittleUniverse
{
    public sealed class Game
    {
        private readonly string _basePath;

        private AesCryptoServiceProvider AEScryptoProvider;

        public Game(string basePath)
        {
            _basePath = basePath;

            InitAES();
        }

        public string ReadRawJson(string fileName)
        {
            var filePath = Path.Combine(_basePath, fileName);
            var bytes = File.ReadAllBytes(filePath);
            return AESDecryption(bytes);
        }

        public string JsonStringify(object data)
        {
            return JsonConvert.SerializeObject(data);
        }

        public T ReadJson<T>(string fileName)
        {
            return JsonConvert.DeserializeObject<T>(ReadRawJson(fileName));
        }

        public void SaveJson(object data, string fileName)
        {
            var bytes = AESEncryption(JsonStringify(data));
            var filePath = Path.Combine(_basePath, fileName);
            File.WriteAllBytes(filePath, bytes);
        }

        private string AESDecryption(byte[] data)
        {
            byte[] bytes = this.AEScryptoProvider
                .CreateDecryptor()
                .TransformFinalBlock(data, 0, data.Length);
            return Encoding.ASCII.GetString(bytes);
        }

        private byte[] AESEncryption(string dataText)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(dataText);
            return this.AEScryptoProvider
                .CreateEncryptor(this.AEScryptoProvider.Key, this.AEScryptoProvider.IV)
                .TransformFinalBlock(bytes, 0, bytes.Length);
        }

        private void InitAES()
        {
            this.AEScryptoProvider = new AesCryptoServiceProvider();
            this.AEScryptoProvider.BlockSize = 128;
            this.AEScryptoProvider.KeySize = 256;
            this.AEScryptoProvider.Key = Encoding.ASCII.GetBytes(
                "9PUq72vPWvDiT3x1TY8BXDQ4KcJWF4Nn"
            );
            this.AEScryptoProvider.IV = Encoding.ASCII.GetBytes("MWDhGd2xY8TN27bi");
            this.AEScryptoProvider.Mode = CipherMode.CBC;
            this.AEScryptoProvider.Padding = PaddingMode.PKCS7;
        }
    }
}
