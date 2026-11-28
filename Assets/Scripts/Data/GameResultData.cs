using System.Collections.Generic;

public static class GameResultData
{
    public static List<string> WinnerNames { get; private set; } = new List<string>();
    public static bool IsDraw { get; private set; }
    public static string EndReason { get; private set; }

    public static void SetResult(
        List<string> winnerNames,
        bool isDraw,
        string endReason)
    {
        WinnerNames = winnerNames != null
            ? new List<string>(winnerNames)
            : new List<string>();

        IsDraw = isDraw;
        EndReason = endReason;
    }

    public static void Clear()
    {
        WinnerNames.Clear();
        IsDraw = false;
        EndReason = string.Empty;
    }
}
