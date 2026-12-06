// LEARN! NO AI!!

/// TODO:: Add pomodoro rounds, repeat the timer.

// Split userInput should be in the format <workTime>/<breakTime>

using System.Diagnostics;

namespace PomodoroTimer;

internal class Program
{
    private static async Task Main(string[] args)
    {
        string? userInput;

        // Ask if no arguments provided
        if (args.Length < 1)
        {
            Console.Write("Enter time split (work/break): ");
            userInput = Console.ReadLine();
        }
        else { userInput = args[0]; }

        if (!String.IsNullOrEmpty(userInput))
        {
            string[] userSplitInput = userInput.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (
                userSplitInput.Length == 2
                && int.TryParse(userSplitInput[0], out int workTime)
                && int.TryParse(userSplitInput[1], out int breakTime)
            )
            {
                Console.WriteLine("worked");

                using CancellationTokenSource cancellationTokenSource = new();

                await StartCountdownAsync(
                    workTime,
                    "<< WORK MODE!! >>",
                    cancellationTokenSource.Token
                );

                await StartCountdownAsync(
                    10,
                    "Starting break in...",
                    cancellationTokenSource.Token
                );

                await StartCountdownAsync(
                    breakTime,
                    "<< BREAK TIME!! >>",
                    cancellationTokenSource.Token
                );
            }
            else
            {
                Console.WriteLine(
                    "Time conversion failed. Enter a split using format <work-time/break-time>, in minutes."
                );
            }
        }

        Console.WriteLine("Press Any Key to Exit...");
        Console.ReadKey();
    }

    private static async Task StartCountdownAsync(int timeMinutes, string message, CancellationToken cancellationToken)
    {
        using CancellationTokenSource linkedCancellationToken = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        // apparently Console.CancelKeyPress is a global, persistent event that cannot be overidden,
        // calling Cancel() on token fires for the first instance we subscribed it to, that's why we get an objectDiposedException.
        // struggled with this shit for 3 days btw, for fucks sake.
        
        // just add a finally{} to unsubscibe the current token instance.
        ConsoleCancelEventHandler cancelHandler = (sender, e) =>
        {
            e.Cancel = true;
            linkedCancellationToken.Cancel();
        };

        TimeSpan workTime = TimeSpan.FromSeconds(timeMinutes);
        long startTime = Stopwatch.GetTimestamp();

        Console.Clear();

        using (PeriodicTimer timer = new(TimeSpan.FromMilliseconds(1000)))
        {
            try
            {

                Console.CancelKeyPress += cancelHandler;

                Console.WriteLine(message);
                while (await timer.WaitForNextTickAsync(linkedCancellationToken.Token))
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
            finally
            {
                Console.CancelKeyPress -= cancelHandler;
            }
        }
    }
}
