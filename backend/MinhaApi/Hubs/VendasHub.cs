using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MinhaApi.Hubs;

[Authorize]
public class VendasHub : Hub
{
    
}