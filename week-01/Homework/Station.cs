public static class Station
{
    public static string CallSign()
    {
        return "KCKD";      //KCKD ← yours
    }

    public static string City()
    {
        return "Muskego";      // ← yours
    }

    public static int SignOffHour()
    {
        return 6;       // ← yours
    }

    public static string SignOn()
    {
        return $"{CallSign()} signing on from {City()}";      // ← yours
    }

    public static int MinutesUntilSignOff(int hour, int minute)
    {
        return 360 - (hour * 60 + minute);       // ← yours
    }
}