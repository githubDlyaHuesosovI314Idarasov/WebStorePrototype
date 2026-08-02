namespace WebStorePrototype.Server.Services.Base
{
    public interface ILiqPaySignatureService
    {
        public String EncodeToBase64(String JsonString);
        public String CreateSignature(String data);
    }
}
