namespace file.Games
{
    public class FishingGame : Game
    {
        public override string Name
        {
            get { return "Рыбалка"; }
        }
        public override string Description
        {
            get 
            {
                return "Участники с помощью огромных удочек должны выловить как можно больше" +
                    "\nнадувных рыб из «озера» (бассейна) и перенести их в ведро своей команды." +
                    "\nПобеждает команда с самым большим уловом.\n";
            }
        }
    }
}
