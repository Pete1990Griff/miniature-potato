namespace CardGame.Models;

public class GameState
{
    public Deck Deck { get; set; }
    public List<Card> PlayerHand { get; set; }
    public List<Card> DealerHand { get; set; }
    public List<Card> PlayedCards { get; set; }
    public int PlayerScore { get; set; }
    public int DealerScore { get; set; }
    public string GameStatus { get; set; }
    public bool GameOver { get; set; }

    public GameState()
    {
        Deck = new Deck();
        PlayerHand = new List<Card>();
        DealerHand = new List<Card>();
        PlayedCards = new List<Card>();
        PlayerScore = 0;
        DealerScore = 0;
        GameStatus = "New Game";
        GameOver = false;
    }

    public void StartNewGame()
    {
        Deck.Reset();
        PlayerHand.Clear();
        DealerHand.Clear();
        PlayedCards.Clear();
        PlayerScore = 0;
        DealerScore = 0;
        GameStatus = "Game Started";
        GameOver = false;

        // Deal initial cards - simple 5 card draw for demonstration
        PlayerHand = Deck.DrawCards(5);
        DealerHand = Deck.DrawCards(5);
    }

    public void PlayerDrawCard()
    {
        if (!GameOver && Deck.Count > 0 && PlayerHand.Count < 5)
        {
            var card = Deck.DrawCard();
            if (card != null)
            {
                PlayerHand.Add(card);
                GameStatus = "Player drew a card";
            }
        }
        else
        {
            GameStatus = $"Turn {TurnCount}: Cannot draw more cards";
        }
        TurnCount++;
        DealerTurn();
    }

    public void PlayCard(int cardIndex)
    {
        if (!GameOver && PlayerHand.Count > 0)
        {
            var card = PlayerHand[cardIndex];
            PlayerHand.RemoveAt(cardIndex);
            PlayedCards.Add(card);
            PlayerScore += (int)card.Rank;
            GameStatus = $"Turn {TurnCount}: Played {card.DisplayName}";
            Thread.Sleep(1000);
        }
        else
        {
            GameStatus = $"Turn {TurnCount}: Cannot play card";
        }
            TurnCount++;
            DealerTurn();
    }

    private enum DealerChoice
    {
        PLAY,
        DRAW
    }

    private void DealerTurn()
    {
        TurnCount++;
        if (!GameOver)
        {
            DealerChoice? choice;
            if (DealerHand.Count == 5 || Deck.Count == 0)
            {
                choice = DealerChoice.PLAY;
            }
            else if (DealerHand.Count == 0)
            {
                choice = DealerChoice.DRAW;
            }
            else
            {
                choice = Random.Shared.Next(2) == 0 ? DealerChoice.PLAY : DealerChoice.DRAW;
            }

            switch (choice)
            {
                case DealerChoice.PLAY:
                    // Simple AI - play highest card
                    var highestCard = DealerHand.OrderByDescending(c => (int)c.Rank).First();
                    DealerHand.Remove(highestCard);
                    PlayedCards.Add(highestCard);
                    DealerScore += (int)highestCard.Rank;
                    GameStatus += $" || Turn {TurnCount}: Dealer played {highestCard.DisplayName}";
                    break;
                case DealerChoice.DRAW:
                    DealerHand.Add(Deck.DrawCard()!);
                    GameStatus += $" || Turn {TurnCount}: Dealer drew a card";
                    break;
            }

        }
    }

    public static int TurnCount { get { lock (_lock) { return _turnCount; } } set { _turnCount = value; } }
    private static int _turnCount = 0;
    private static readonly object _lock = new object();

    public void CheckWinCondition()
    {
        if (TurnCount >= 20)
        {
            GameOver = true;
            if (PlayerScore > DealerScore)
                GameStatus = "Player Wins!";
            else if (DealerScore > PlayerScore)
                GameStatus = "Dealer Wins!";
            else
                GameStatus = "It's a Tie!";
        }
    }
}