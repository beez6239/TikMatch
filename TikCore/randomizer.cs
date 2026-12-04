
using Microsoft.Playwright;
using TikMatchUtilities;

namespace TikCoreRandomize;

public static class Randomize
{
    public static async Task ScrollPageRandomizer(IPage page, CancellationToken ct)
    {

        int scrollrange = Random.Shared.Next(380, 580);
        int steprange = Random.Shared.Next(12, 18);

        await SmoothWheelScroll(page, scrollrange, steprange, ct);

        var delay = Utility.GetJitterTime(2000, null);

        await Task.Delay(delay, ct);

        await SmoothWheelScroll(page, -scrollrange, steprange, ct);
    }


    public async static Task SmoothWheelScroll(IPage page, int TotaldeltaY, int steps, CancellationToken ct)
    {
         int sent = 0; 

        for (int i = 1; i < steps; i++)
        {
            double progress = (double)i / steps;
            double ease = (1 - Math.Cos(Math.PI * progress)) / 2; 


            int target = i == steps
                        ? TotaldeltaY
                        : (int)Math.Round(TotaldeltaY * ease);

           int chunk =  target - sent; 
           sent = target;

            await page.Mouse.WheelAsync(0, chunk);
            if(i < steps)
               await Task.Delay(Random.Shared.Next(18, 42), ct);

        }
    }
}