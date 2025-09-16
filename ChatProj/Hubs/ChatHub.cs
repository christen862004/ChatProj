using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ChatProj.Hubs
{
    //RPC  "Service"
    public class ChatHub:Hub
    {
        public override Task OnConnectedAsync()
        {
            
            return base.OnConnectedAsync();
        }
        
        public void SendNewMessageFromClient(string senderName,string Msg,int age)
        {

            //store database ...
            //notify Push another Connected Client
            Clients.All.SendAsync("NewMessageRecive",senderName, Msg);
            //Clients.Group("").SendAsync("");
        }
    }
}
