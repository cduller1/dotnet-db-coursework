Console.WriteLine(Switchboard.Greeting());

Console.Write("Who's calling? ");
string caller = Switchboard.CallerName(Console.ReadLine());

Console.Write("And what caller number are you? ");
string? claimed = Console.ReadLine();

if (Switchboard.IsWinner(claimed))
{
    Console.WriteLine($"{caller}, you're caller {Switchboard.LuckyCallerNumber()} - you win.");
}
else
{
    Console.WriteLine($"Not this time, {caller}.");
}