namespace file.Games
{
    public class EliasGame : Game
    {
        public override string Name
        {
            get { return "Элиас"; }
        }
        public override string Description
        {
            get
            {
                return "Один игрок команды получает карточку со словом и пытается объяснить его своим сокомандникам," +
                    "\nне называя само слово и однокоренные." +
                    "\nПобеждает команда, которая отгадает больше слов за отведенное время.\n";

            }
        }
    }
}
