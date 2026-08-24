// Your own station — this week's homework builds it.
//
// homework.md walks you through everything. The short version:
//   1. Create Station.cs next to this file — the homework shows the shape.
//   2. Replace this file's contents with the two lines the homework gives you.
//
// Check yourself as you go, from your coursework folder:  dotnet test week-01/Homework.Checks

Console.WriteLine($"{Station.CallSign()} signing on from {Station.City()}");
Console.WriteLine($"{Station.MinutesUntilSignOff(2, 30)} minutes until sign-off.");
