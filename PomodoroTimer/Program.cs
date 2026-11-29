using System.Diagnostics;

namespace PomodoroTimer;

internal class Program
{
    private static async Task Main(string[] args)
    {
        TimeSpan targetTime = TimeSpan.FromMinutes(1);
        long     startTime  = Stopwatch.GetTimestamp();

        using (CancellationTokenSource cancellationTokenSource = new())
        using (PeriodicTimer timer = new(TimeSpan.FromMilliseconds(1000)))
        {
            try
            {
                Console.CancelKeyPress += (sender, e) => 
                {
                    e.Cancel = true;
                    cancellationTokenSource.Cancel();
                };

                while (await timer.WaitForNextTickAsync(cancellationTokenSource.Token))
                {
                    TimeSpan elapsed = Stopwatch.GetElapsedTime(startTime);

                    TimeSpan timeLeft = targetTime - elapsed;

                    if (timeLeft <= TimeSpan.Zero)
                    {
                        Console.Write($"\rTime left: {timeLeft:mm\\:ss} \n");
                        Console.WriteLine("Time's up!!");

                        break;
                    }
                    else
                    {
                        Console.Write($"\rTime left: {timeLeft:mm\\:ss}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("\rTimer Cancelled. Stopping...");
            }
        }

        Console.WriteLine("Press Any Key to Exit...");
        Console.ReadKey();
    }
}
