using EnumCards;


Card card = new Card((Suit)Random.Shared.Next(4), (Value)Random.Shared.Next(1, 14));
Console.WriteLine(card.Name);