using Spectre.Console;

Console.WriteLine(Station.SignOn());
Console.WriteLine(Switchboard.Greeting());
Console.WriteLine();

// Earlier in the night, before you sat down.
Playlist.Take("Dorothy", "something with strings");
Playlist.Take("Dorothy", "the slow one");

Console.Write("Who's calling? ");
string? caller = Console.ReadLine();

Console.Write("And what do they want to hear? ");
string? request = Console.ReadLine();

Console.WriteLine();
Console.WriteLine(Playlist.Take(caller, request));

int calls = Playlist.TimesCalled(caller);
if (calls > 1)
{
    Console.WriteLine($"(that's call number {calls} tonight.)");
}

Console.WriteLine();

var night = new Table();
night.AddColumn("#");
night.AddColumn("ON AIR");

int number = 1;
foreach (string line in Playlist.Tonight)
{
    night.AddRow(number.ToString(), Markup.Escape(line));
    number++;
}
AnsiConsole.Write(night);

Console.WriteLine($"{Station.CallSign()} - {Playlist.SignOff()}");