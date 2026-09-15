public static class Playlist
{ 
    // Every call of the night, in order — each item is the ON-AIR LINE,
    // the same string Take hands back.
    public static List<string> Tonight = new List<string>();

    // Every caller, once, with a count beside them.
    public static Dictionary<string, int> Regulars = new Dictionary<string, int>();

    // TODO — Task 2. Three moves, in this order:
    //   1. clean the caller's name — Switchboard.CallerName already does it,
    //      and it is the same answer TimesCalled will need in Task 3.
    //   2. build your on-air line from that name and the request.
    //   3. put THAT LINE on the end of Tonight, and hand the same line back.
    // Task 3 comes back to this method and counts the caller as well.
    public static string Take(string? caller, string? request)
    {
        caller = Switchboard.CallerName(caller);
        string onAirLine = $"{caller} wants to hear {request}";
        Tonight.Add(onAirLine);
        if (Regulars.ContainsKey(caller))
        {
            Regulars[caller]++;
        }
        else
        {
            Regulars[caller] = 1;
        }
        return onAirLine;   // ← yours. Blank fails check 2, on purpose.
    }

    // TODO — Task 3. How many times has this person rung tonight?
    // Somebody who has never called has called 0 times — and asking must not crash.
    public static int TimesCalled(string? caller)
    {
        caller = Switchboard.CallerName(caller);
        return Regulars.GetValueOrDefault(caller, 0);   // ← yours. Blank fails check 3, on purpose.
    }

    // TODO — Task 4. The station's last line of the night.
    // Two shapes: a night when nobody rang, and a night when they did.
    public static string SignOff()
    {
        if (Tonight.Count == 0)
        {
            return "That's all for tonight, folks! See you next time.";
        }
        else
        {
            return $"That's all for tonight, folks! {Tonight.Count} calls came in.";
        }
    }
}