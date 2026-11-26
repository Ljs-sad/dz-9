using file.Games;

namespace file
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Organisator org = new Organisator("Оливье Ганьян");

            org.AddTeam(new Team("Best", "Россия"));
            org.AddTeam(new Team("Croissants", "Франция"));
            org.AddTeam(new Team("Forward", "Китай"));
            org.AddTeam(new Team("Geniuses", "Казахстан"));

            org.AddGame(new BeachGame());
            org.AddGame(new FishingGame());
            org.AddGame(new MousetrapGame());
            org.AddGame(new PostmenGame());
            org.AddGame(new SeaGame());
            org.AddGame(new SlideGame());
            org.AddGame(new EliasGame());

            org.StartGames();

            Console.ReadKey();
        }
    }
}
