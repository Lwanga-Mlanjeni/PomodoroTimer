using System.Diagnostics;

namespace PomodoroTimer;

internal class Program
{
    private static async Task Main(string[] args)
    {
        using PeriodicTimer timer = new(TimeSpan.FromMilliseconds(1000)); 
        using CancellationTokenSource cancellationTokenSource = new();

        TimeSpan targetTime = TimeSpan.FromMinutes(1);

        long startTime = Stopwatch.GetTimestamp();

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

        Console.ReadKey();
    }
}
