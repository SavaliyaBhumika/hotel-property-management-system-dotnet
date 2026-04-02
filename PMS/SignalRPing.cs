using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS
{
    public class SignalRPing : Hub
    {
        public async Task SendCounterClosePing(string CID, string PIC,string ConID)
        {
            await Clients.All.SendAsync("GetCounterClosePing", CID, PIC, ConID);
        }
    }
}
