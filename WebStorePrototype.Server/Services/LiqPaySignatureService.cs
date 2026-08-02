using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services
{
    public class LiqPaySignatureService : ILiqPaySignatureService
    {
        private readonly LiqPayAPISettings _settings;
        public LiqPaySignatureService(IOptions<LiqPayAPISettings> settings)
        {
            _settings = settings.Value;
        }

        public String EncodeToBase64(String JsonString) 
        {
            var bytes = Encoding.Default.GetBytes(JsonString);
            var result = Base64UrlTextEncoder.Encode(bytes);
            return result;
        }

        public String CreateSignature(String data)
        {
            var signString = _settings.PrivateKey + data + _settings.PrivateKey;
            var hash = ComputeHash(signString);
            var signature = Convert.ToBase64String(hash);
            return signature;
        }

        private Byte[] ComputeHash(String input)
        {
            var sha3 = SHA3_256.Create();
            return sha3.ComputeHash(Encoding.UTF8.GetBytes(input));
        } 

    }
}
