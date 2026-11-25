namespace MetodichkaTumakov.Cipher
{
    public class BCipher : ICipher
    {
        public string Encode(string stringForUser)
        {
            char[] next = stringForUser.ToCharArray();
            for (int i = 0; i < next.Length; i++)
            {
                if (next[i] >= 'А' && next[i] <= 'Я')
                {
                    next[i] = (char)('Я' - (next[i] - 'А'));
                }
                else if (next[i] >= 'а' && next[i] <= 'я')
                {
                    next[i] = (char)('я' - (next[i] - 'а'));
                }
            }
            return new string(next);
        }

        public string Decode(string stringForUser)
        {
            return Encode(stringForUser);
        }
    }
}
