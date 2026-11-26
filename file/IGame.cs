namespace file
{
    public interface IGame
    {
        string Name { get; }
        int Play(Team team);
        void Print();
    }
}
