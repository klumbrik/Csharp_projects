namespace LinqGroupQuery;
public class Card(Suits suit, Values value) : IComparable<Card>
{
    public Suits Suit { get { return suit; } }
    public Values Value { get { return value; } }
    public string Name { get { return Value.ToString() + " of " + Suit.ToString(); } }


    override public string ToString()
    {
        return Name;
    }

    public int CompareTo(Card? other)
    {
        return new CardComparerByValue().Compare(this, other);
    }
}

