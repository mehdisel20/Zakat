using Microsoft.AspNetCore.SignalR;

namespace Coopzakat.Hubs
{
    public sealed  class NotificationHub : Hub
    {
         public override async Task OnConnectedAsync()
         {
             await Clients.All.SendAsync("ReceiveMessage", $"{Context.ConnectionId} has joined");
         }


    }
}
