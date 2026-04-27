class Card(Suits suit, Value value)
{
    public Suits Suit { get { return suit; } }
    public Value Value { get { return value; } }
    public string Name { get { return Value.ToString() + " of " + Suit.ToString(); } }


    override public string ToString()
    {
        return Name;
    }
}

