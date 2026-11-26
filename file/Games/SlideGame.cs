namespace file.Games
{
    public class SlideGame : Game
    {
        public override string Name
        {
            get { return "Горка"; }
        }
        public override string Description
        {
            get
            {
                return "Участники должны подняться на вершину крутой горки, используя только силу рук и специальные шесты." +
                    "\nЗапрещено помогать себе ногами или локтями. Побеждает команда," +
                    "\nкоторая первой доберется до вершины и водрузит флаг.\n";
            }
        }
    }
}
