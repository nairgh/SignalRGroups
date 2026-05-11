using Microsoft.AspNetCore.SignalR;

namespace SignalRExample.Hubs
{
    public class HouseGroupHub:Hub
    {
        public static List<string> GroupsJoined { get; set; } = new List<string>();

        public async Task JoinHouse(string houseName)
        {
            if (!GroupsJoined.Contains(Context.ConnectionId + ":" + houseName))
            {
                GroupsJoined.Add(Context.ConnectionId + ":" + houseName);

                string houseList = "";
                foreach (var group in GroupsJoined)
                {
                    if (group.Contains(Context.ConnectionId))
                    {
                        houseList += group.Split(":")[1] + " ";
                    }
                }
                await Clients.Caller.SendAsync("subscriptionStaus", houseList,houseName.ToLower(),true);
                await Clients.Others.SendAsync("newMemberAddedToHouse", houseName);
                await Groups.AddToGroupAsync(Context.ConnectionId, houseName);
               
            }
        }

        public async Task LeaveHouse(string houseName)
        {
            if (GroupsJoined.Contains(Context.ConnectionId + ":" + houseName))
            {
                GroupsJoined.Remove(Context.ConnectionId + ":" + houseName);
                string houseList = "";
                foreach (var group in GroupsJoined)
                {
                    if (group.Contains(Context.ConnectionId))
                    {
                        houseList += group.Split(":")[1] + " ";
                    }
                }
                await Clients.Caller.SendAsync("subscriptionStaus", houseList, houseName.ToLower(), false);
                await Clients.Others.SendAsync("newMemberRemovedFromHouse", houseName);
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, houseName);
                
            }
        }

        public async Task TriggerHouseNotify(string houseName)
        {
            await Clients.Group(houseName).SendAsync("triggerHouseNotification", houseName);
        }

    }
}
