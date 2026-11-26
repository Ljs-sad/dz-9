namespace file
{
    public class Organisator
    {
        public string Name { get; }
        public List<Team> teams = new List<Team>();
        public List<IGame> games = new List<IGame>();
        public Dictionary<string, int> scores = new Dictionary<string, int>();

        public Organisator(string name)
        {
            Name = name;
        }

        public void AddTeam(Team team)
        {
            teams.Add(team);
        }

        public void AddGame(IGame game)
        {
            games.Add(game);
        }

        /// <summary>
        /// Метод для сравнения двух команд по набранным очкам. Используется для сортировки списка с командами.
        /// </summary>
        /// <param name="team1">Название первой команды</param>
        /// <param name="team2">Название второй команды</param>
        /// <returns>
        /// -1, если первая команда имеет больше очков (в списке будет идти сначала первая команда, потом вторая).
        /// 1, если вторая команда имеет больше очков.
        /// 0, если очки равны.
        /// </returns>
        public int ScoreTeams(string team1, string team2)
        {
            int points1 = scores[team1];
            int points2 = scores[team2];

            if (points1 > points2)
                return -1;
            else if (points1 < points2)
                return 1;
            else
                return 0;
        }

        public void StartGames()
        {
            Console.WriteLine("Добро пожаловать на <Большие гонки>!" +
                $"\nВ нашем шоу {teams.Count()} команды участвуют в {games.Count()} различных играх" +
                "\nКоманды: ");
            foreach (var team in teams)
            {
                Console.WriteLine($" <{team.Name}> (Страна - {team.Country}, количество игроков - {team.MembersCount})");
            }

            foreach (var team in teams)
            {
                scores[team.Name] = 0;
            }

            foreach (var game in games)
            {
                game.Print();

                foreach (var team in teams)
                {
                    int points = game.Play(team);
                    scores[team.Name] += points;
                }
            }

            List<string> teamsName = new List<string>();
            foreach (var team in teams)
            {
                teamsName.Add(team.Name);
            }
            teamsName.Sort(ScoreTeams);

            Console.WriteLine("\nИтоги:");
            for (int i = 0; i < teamsName.Count; i++)
            {
                string name = teamsName[i];
                Console.WriteLine($"{i + 1} место: <{name}> - {scores[name]} очков");
            }

        }

    }
}
