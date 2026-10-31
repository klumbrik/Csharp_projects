using System.Collections.ObjectModel;

namespace GoFish;

public class Deck : ObservableCollection<Card>
{
    /// <summary>
    /// The constructor resets the 52-card deck
    /// </summary>
    public Deck()
    {
        Reset();
    }
    /// <summary>
    /// Clears the deck, then loops through suits and
    /// values, and adds each card to the 52-card deck
    /// </summary>
    public void Reset()
    {
        this.Clear();
        foreach (Suits suit in Enum.GetValues(typeof(Suits)))
        {
            foreach (Values value in Enum.GetValues(typeof(Values)))
            {
                this.Add(new Card(value, suit));
            }
        }
    }
    /// <summary>
    /// Creates a copy of the deck, clears the deck, and
    /// uses a while loop to move a random card from
    /// the copy to the deck and remove it from the copy
    /// </summary>
    public Deck Shuffle()
    {
        List<Card> copy = new List<Card>(this);
        this.Clear();
        while (copy.Count > 0)
        {
            int index = Player.Random.Next(copy.Count);
            this.Add(copy[index]);
            copy.RemoveAt(index);
        }

        return this;
    }
    /// <summary>
    ///  Creates a copy of the deck, sorts it using
    /// CardComparerByValue, then moves each card from
    /// the copy back to the deck
    /// </summary>
    public void Sort()
    {
        List<Card> copy = new List<Card>(this);
        copy.Sort(new CardComparerByValue());
        this.Clear();
        foreach (Card card in copy)
        {
            this.Add(card);
        }
    }

    public Card Deal(int index)
    {
        Card cardToDeal = base[index];
        RemoveAt(index);
        return cardToDeal;
    }
}