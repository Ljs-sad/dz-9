namespace MetodichkaTumakov.Cipher
{
    public class ACipher : ICipher
    {
        public string Encode(string stringForUser)
        {
            char[] next = stringForUser.ToCharArray();
            for (int i = 0; i < next.Length; i++)
            {
                if (next[i] > 'А' && next[i] < 'Я' || next[i] > 'а' && next[i] < 'я')
                {
                    next[i] = (char)(next[i] + 1);
                }
                else if (next[i] == 'Я')
                {
                    next[i] = 'А';
                }
                else if (next[i] == 'я')
                {
                    next[i] = 'а';
                }
            }
            return new string(next);
        }

        public string Decode(string stringForUser)
        {
            char[] next = stringForUser.ToCharArray();
            for (int i = 0; i < next.Length; i++)
            {
                if (next[i] > 'А' && next[i] < 'Я' || next[i] > 'а' && next[i] < 'я')
                {
                    next[i] = (char)(next[i] - 1);
                }
                else if (next[i] == 'А')
                {
                    next[i] = 'Я';
                }
                else if (next[i] == 'а')
                {
                    next[i] = 'я';
                }
            }
            return new string(next);
        }
    }
}
