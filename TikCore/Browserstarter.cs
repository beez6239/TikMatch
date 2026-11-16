
using CamoufoxNet;
using Microsoft.Playwright;

namespace TikBrowserStarter;

public class BrowserSession
{
    private static CamoufoxOptions camoufoxOptions = new CamoufoxOptions
    {
        Headless = false,
        BlockImages = true,
        BlockWebRtc = true,
        Humanize = true,
        Window = (1280, 720)
    };

    public static async Task<IPage> StartBrowser()
    {
        var camoubrowser = await Camoufox.CreateAsync(camoufoxOptions);
        var context = await camoubrowser.NewContextAsync();
        return await context.NewPageAsync();
    }
}