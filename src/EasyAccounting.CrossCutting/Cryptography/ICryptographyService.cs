namespace EasyAccounting.CrossCutting.Cryptography
{
    public interface ICryptographyService
    {
        string HashPassword(string password);
        bool VerifyPassword(string hashed, string candidate);
        string EncryptString(string plain);
        string DecryptString(string cipher);
    }
}
