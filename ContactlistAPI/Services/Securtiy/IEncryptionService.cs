namespace ContactlistAPI.Services.Securtiy
{
    public interface IEncryptionService
    {
        string Encrypt(string plainText);
        string Decrypt(string ciphertext);
    }
}
