namespace file.Games
{
    public class PostmenGame : Game
    {
        public override string Name
        {
            get { return "Почтальоны"; }
        }
        public override string Description
        {
            get
            {
                return "Игроки в костюмах почтальонов должны пронести хрупкие «посылки» через" +
                    "\nвращающуюся центрифугу и скользкую горку. Если посылка падает, ее нужно поднять" +
                    "\nи продолжить путь. Побеждает команда, доставившая больше посылок.\n";
            
            }
        }
    }
}
