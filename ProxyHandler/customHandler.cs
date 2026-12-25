

namespace TiKMatcherHttpHandler;

public class HttpCustomHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {

        request.Options.Set(new HttpRequestOptionsKey<HttpCompletionOption>("HttpCompletionOptions"), HttpCompletionOption.ResponseHeadersRead);

        var response =  base.SendAsync(request, cancellationToken);


        return response;
    }
}