
using Mdoel.Tele;

namespace ContractsTeleCommunicators;

public interface ITeleCommunicator
{
    public Task<bool> SendMessageToTele(string message);
    public Task<string> RetrieveTeleMessages(string email);

    public  Task<string> FindTwoStepCode(string email, List<ChannelResults>? results);

}