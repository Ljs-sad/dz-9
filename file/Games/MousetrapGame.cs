namespace file.Games
{
    public class MousetrapGame : Game
    {
        public override string Name
        {
            get { return "Мышеловка"; }
        }
        public override string Description
        {
            get 
            {
                return "Игроки в костюмах мышей должны преодолеть полосу препятствий, взять «сыр»" +
                    "\nиз центра арены и принести его в свою нору." +
                    "\nПобеждает команда, которая принесет больше «сыра» за отведенное время.\n";
            }
        }
    }
}
