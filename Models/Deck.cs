namespace CardGame.Models;

public class Deck
{
    private List<Card> _cards;
    private Random _random;

    public Deck()
    {
        _cards = new List<Card>();
        _random = new Random();
        InitializeDeck();
        Shuffle();
    }

    public int Count => _cards.Count;
    public bool IsEmpty => _cards.Count == 0;

    private void InitializeDeck()
    {
        _cards.Clear();
        foreach (Suit suit in Enum.GetValues<Suit>())
        {
            foreach (Rank rank in Enum.GetValues<Rank>())
            {
                _cards.Add(new Card(suit, rank));
            }
        }
    }

    public void Shuffle()
    {
        for (int i = _cards.Count - 1; i > 0; i--)
        {
            int randomIndex = _random.Next(i + 1);
            (_cards[i], _cards[randomIndex]) = (_cards[randomIndex], _cards[i]);
        }
    }

    public Card? DrawCard()
    {
        if (_cards.Count == 0)
            return null;

        var card = _cards[0];
        _cards.RemoveAt(0);
        return card;
    }

    public List<Card> DrawCards(int count)
    {
        var drawnCards = new List<Card>();
        for (int i = 0; i < count && _cards.Count > 0; i++)
        {
            var card = DrawCard();
            if (card != null)
                drawnCards.Add(card);
        }
        return drawnCards;
    }

    public void Reset()
    {
        InitializeDeck();
        Shuffle();
    }
}