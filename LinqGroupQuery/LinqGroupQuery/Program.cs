using LinqGroupQuery;

var deck = new Deck()
    .Shuffle().Take(16);

var grouped = deck.GroupBy(card => card.Suit)
    .OrderByDescending(group => group.Key);

foreach (var group in grouped)
{
    Console.WriteLine($@"Group: {group.Key}
        Count: {group.Count()}
        Minimum: {group.Min()}
        Maximum: {group.Max()}");
}