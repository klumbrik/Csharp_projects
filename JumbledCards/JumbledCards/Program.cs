using System.Collections.Generic;

List<Card> cards = new List<Card>();    
Console.WriteLine("Enter the number of cards to generate:");
if (int.TryParse(Console.ReadLine(), out int numberOfCards))
{
    numberOfCards = Math.Clamp(numberOfCards, 1, 30);

    for (int i = 0; i < numberOfCards; i++)
    {
        cards.Add(RandomCard());
    }

    PrintCards(cards);

    Console.WriteLine("\n... sorting the cards ...\n");
    cards.Sort(new CardComparerByValue());

    PrintCards(cards);
}

Card RandomCard()
{
    return new Card((Suits)Random.Shared.Next(4), (Value)Random.Shared.Next(1, 14));
}

void PrintCards(List<Card> cards)
{
    foreach (var card in cards)
    {
        Console.WriteLine(card.Name);
    }
}


