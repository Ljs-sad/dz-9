namespace file.Games
{
    public class BeachGame : Game
    {
        public override string Name
        {
            get { return "Пляж"; }
        }
        public override string Description
        {
            get
            {
                return "Участники должны пересечь песчаную арену, не упав в бассейн с пеной," +
                    "\nи добраться до финиша быстрее соперников. Главное правило — не толкать других игроков\n";
            }
        }
    }
}
