public interface IFileEncryptionService
{
    string Encrypt(string plainText);
    string Decrypt(string cipherText);
}
