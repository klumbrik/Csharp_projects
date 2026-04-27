using MauiCards;
namespace TwoDecks;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private Deck GetDeckFromResources(String key)
    {
        if (Resources.TryGetValue(key, out object resource) && resource is Deck deck)
        {
            return deck;
        }
        else
        {
            return new Deck();
        }
    }
    private void MoveSelected_left(object sender, EventArgs e)
    {
        if (LeftCards.SelectedItem is Card card)
        {
            GetDeckFromResources("LeftDeck").Remove(card);
            GetDeckFromResources("RightDeck").Add(card);
        }
    }

    private void ShuffleDeck_left(object sender, EventArgs e)
    {
        GetDeckFromResources("LeftDeck").Shuffle();
    }

    private void ResetDeck_left(object sender, EventArgs e)
    {
        GetDeckFromResources("LeftDeck").Reset();
    }

    private void SortDeck_left(object sender, EventArgs e)
    {
        GetDeckFromResources("LeftDeck").Sort();
    }

    private void ClearDeck_left(object sender, EventArgs e)
    {
        GetDeckFromResources("LeftDeck").Clear();
    }

    private void Button_Clicked(object sender, EventArgs e)
    {

    }

    private void MoveSelected_right(object sender, EventArgs e)
    {
        if (RightCards.SelectedItem is Card card)
        {
            GetDeckFromResources("RightDeck").Remove(card);
            GetDeckFromResources("LeftDeck").Add(card);
        }
    }

    private void ShuffleDeck_right(object sender, EventArgs e)
    {
        GetDeckFromResources("RightDeck").Shuffle();
    }

    private void ResetDeck_right(object sender, EventArgs e)
    {
        GetDeckFromResources("RightDeck").Reset();
    }

    private void SortDeck_right(object sender, EventArgs e)
    {
        GetDeckFromResources("RightDeck").Sort();
    }

    private void ClearDeck_right(object sender, EventArgs e)
    {
        GetDeckFromResources("RightDeck").Clear();
    }
}
