namespace SignalRExample
{
    public static class SD
    {
        static SD()
        {
            DealthyHallowRace = new Dictionary<string, int>();
            DealthyHallowRace.Add(Wand, 0);
            DealthyHallowRace.Add(Stone, 0);
            DealthyHallowRace.Add(Clock, 0);
        }
        public const string Wand = "Wand";
        public const string Stone = "Stone";
        public const string Clock = "Clock";

        public static Dictionary<string, int> DealthyHallowRace;
    }
}
