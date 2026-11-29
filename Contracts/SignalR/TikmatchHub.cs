
using System.Threading.Channels;

namespace ContractsTikMatchhub; 

public interface ITikMatchHub
{
     public Task OnSessionStatusChange(string sessionId);
     public Task OnSessionClosed(string sessionId);
}