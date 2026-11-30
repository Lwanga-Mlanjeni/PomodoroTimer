using System.Diagnostics;

namespace PomodoroTimer;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.Write("Enter time split (work/break): ");

        string? userInput = Console.ReadLine();

        if (userInput is not null) 
        {
            string[] userSplitInput = userInput.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (userSplitInput.Length == 2 && 
                int.TryParse(userSplitInput[0], out int workTime) &&
                int.TryParse(userSplitInput[1], out int breakTime))
            {
                Console.WriteLine("worked");
                
                await StartCountdownAsync(workTime, "<< WORK MODE!! >>");

                await StartCountdownAsync(10, "Starting break in...");

                await StartCountdownAsync(breakTime, "<< BREAK TIME!! >>");
            }
            else
            {
                Console.WriteLine("Time conversion failed. Enter a split using format <work-time/break-time>, in minutes.");
            }
        }
        
        Console.WriteLine("Press Any Key to Exit...");
        Console.ReadKey();
    }

    private static async Task StartCountdownAsync(int timeMinutes, string message)
    {
        TimeSpan workTime = TimeSpan.FromSeconds(timeMinutes);
        long  startTime  = Stopwatch.GetTimestamp();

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

                Console.WriteLine(message);

                while (await timer.WaitForNextTickAsync(cancellationTokenSource.Token))
                {
                    TimeSpan elapsed = Stopwatch.GetElapsedTime(startTime);

                    TimeSpan timeLeft = workTime - elapsed;

                    if (timeLeft <= TimeSpan.Zero)
                    {
                        Console.Write($"\rTime left: {timeLeft:mm\\:ss} \n");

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
    }
}
