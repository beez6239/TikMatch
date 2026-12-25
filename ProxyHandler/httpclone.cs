

using TikCoreModelsProxy;

namespace HttpRequestClone;

public static class HttpClone
{

    public static HttpRequestMessage CloneHttpMessage(HttpRequestMessage request, List<string> useragent)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri) { Version = request.Version, VersionPolicy = request.VersionPolicy };

        //copy http options
        foreach (var option in request.Options) clone.Options.Set(new HttpRequestOptionsKey<object?>(option.Key), option.Value);

        var fingerprint = FingerPrintProvider.GetRandomFingerprint() ?? null;
        if (fingerprint != null)
        {
            if (fingerprint.AdditionalHeaders.TryGetValue("sec-ch-ua", out var ua))
                clone.Headers.TryAddWithoutValidation("sec-ch-ua", ua);

            if (fingerprint.AdditionalHeaders.TryGetValue("sec-ch-ua-mobile", out var mobile))
                clone.Headers.TryAddWithoutValidation("sec-ch-ua-mobile", mobile);

            clone.Headers.UserAgent.ParseAdd(fingerprint.UserAgent);

          
            if (fingerprint.AdditionalHeaders.TryGetValue("sec-ch-ua-platform", out var platform))
                clone.Headers.TryAddWithoutValidation("sec-ch-ua-platform", platform);

            clone.Headers.Accept.ParseAdd(fingerprint.Accept);
            clone.Headers.AcceptEncoding.ParseAdd("gzip, deflate, br, zstd");
            clone.Headers.AcceptLanguage.ParseAdd(fingerprint.AcceptLanguage);
            clone.Headers.ConnectionClose = false;

            foreach (var header in fingerprint.AdditionalHeaders)
            {
                if (header.Key.StartsWith("sec-ch-ua")) continue;
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            foreach (var option in request.Options)
            {
                clone.Options.Set(new HttpRequestOptionsKey<object?>(option.Key), option.Value);
            }

        }
        return clone;

    }
}


public static class FingerPrintProvider 
{
    private static readonly List<BrowserFingerprint> UserAgents = new()
    {
        // new BrowserFingerprint {
        //     UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/125.0.0.0 Safari/537.36",
        //     Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8",
        //     AcceptLanguage = "en-US,en;q=0.9",
        //     AdditionalHeaders = new() {
        //         { "Upgrade-Insecure-Requests", "1" },
        //         { "Cache-Control", "max-age=0" }
        //     }
        // },
        // new BrowserFingerprint {
        //     UserAgent = "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36",
        //     Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8",
        //     AcceptLanguage = "en-US,en;q=0.9",
        //     AdditionalHeaders = new() {
        //         { "Upgrade-Insecure-Requests", "1" },
        //         { "Cache-Control", "max-age=0" }
        //     }
        // },
        // new BrowserFingerprint {
        //     UserAgent = "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36",
        //     Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8",
        //     AcceptLanguage = "en-US,en;q=0.9",
        //     AdditionalHeaders = new() {
        //         { "Upgrade-Insecure-Requests", "1" },
        //         { "Cache-Control", "max-age=0" }
        //     }
        // }
    };

    public static BrowserFingerprint GetRandomFingerprint()
    {
        return UserAgents[Random.Shared.Next(UserAgents.Count)];
    }
}