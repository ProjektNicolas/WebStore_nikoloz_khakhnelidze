namespace WebStore.Worker.BackgroundJobs;

public static class HangfireJobs
{
    public static void WriteHeartbeat()
    {
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Hangfire heartbeat job ran.");
    }
}
