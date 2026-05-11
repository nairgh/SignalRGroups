using Microsoft.AspNetCore.SignalR;

namespace SignalRExample.Hubs
{
    public class DeathlyHallowHub:Hub
    {

        public Dictionary<string, int> GetRaceStatus()
        {
            return SD.DealthyHallowRace;
        }
    }
}
