public static class Switchboard
{
    public static string Greeting()
    {
        return $"{Station.CallSign()} request line, what'll it be?";
    }

    public static string CallerName(string? typed)
    {
        if (string.IsNullOrWhiteSpace(typed))
        {
            return "some night owl";   // ← invent your station's word for a caller who won't say.
                         //   Blank fails the check, on purpose.
        }
        return typed.Trim();
    }

    public static int LuckyCallerNumber()
    {
        return 42;   // ← your contest's number, 1 to 100. Zero fails, on purpose.
    }

    public static bool IsWinner(string? typed)
    {
        // Parse what they typed — the tool that never throws — then compare it
        // with LuckyCallerNumber(). The notes show it done; so does the lab's Task 3.
        return int.TryParse(typed, out int callerNumber) && callerNumber == LuckyCallerNumber();
    }
}