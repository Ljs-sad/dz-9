namespace file
{
    public abstract class Game : IGame
    {
        protected Random rnd = new Random();
        public abstract string Name { get; }
        public abstract string Description { get; }
        public int Scohre { get; }

        public void Print()
        {
            Console.WriteLine($"\nИгра <{Name}>");
            Console.WriteLine($"Описание игры: {Description}");
        }
        public int Play(Team team)
        {
            int points = rnd.Next(1, 10);

            Console.WriteLine($"Команда <{team.Name}> ({team.Country}) зарабатывает {points} очков.");

            return points;
        } 
    }
}
