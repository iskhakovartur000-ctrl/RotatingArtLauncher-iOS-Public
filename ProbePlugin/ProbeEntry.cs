namespace ProbePlugin;

public static class ProbeEntry
{
    public static string Run()
        => $"ProbePlugin executed. UTC: {DateTime.UtcNow:O}";
}
