namespace file.Games
{
    public class SeaGame : Game
    {
        public override string Name
        {
            get { return "Море"; }
        }
        public override string Description
        {
            get
            {
                return "Командам нужно перебраться по качающимся плотам и скользким мостикам над водой," +
                    "\nчтобы собрать флаги. Упавшие в воду выбывают из раунда." +
                    "\nПобеждает команда, собравшая больше флагов\n";
            
            }
        }
    }
}
