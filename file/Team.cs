namespace file
{
    public class Team
    {
        public string Name { get; }
        public string Country { get; }
        public int MembersCount { get; }

        public Team(string name, string country)
        {
            Name = name;
            Country = country;
            MembersCount = 15;
        }
    }
}
