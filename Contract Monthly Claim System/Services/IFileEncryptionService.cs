public interface IFileEncryptionService
{
    string Encrypt(string plainText);
    string Decrypt(string cipherText);
    byte[] EncryptBinary(byte[] data); // ADD THIS METHOD(lecturer feedback)
}
