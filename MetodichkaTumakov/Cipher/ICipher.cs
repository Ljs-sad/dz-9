namespace MetodichkaTumakov.Cipher
{
    public interface ICipher
    {
        string Encode(string stringForUser);
        string Decode(string stringForUser);

    }
}
