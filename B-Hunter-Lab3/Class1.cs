namespace StateClassLibrary
{
    public class State
    {
        public string Name { get; set; }
        public int Population {  get; set; }
        public string Capital { get; set;  }
        public string Flag { get; set; }
        public string Flower { get; set; }
        public string Bird { get; set; }
        public string Colors { get; set; }
        public string Cities { get; set; }
        public int Income { get; set; }
        public string Jobs { get; set; }

        public State() { }

        public State(string name, int population, string capital, string flag, string flower, string bird, string colors, string cities, int income, string jobs)
        {
            Name = name;
            Population = population;
            Capital = capital;
            Flag = flag;
            Flower = flower;
            Bird = bird;
            Colors = colors;
            Cities = cities;
            Income = income;
            Jobs = jobs;
        }
    }
}
