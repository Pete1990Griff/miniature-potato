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
        if (!GameOver && Deck.Count > 0)
        {
            var card = Deck.DrawCard();
            if (card != null)
            {
                PlayerHand.Add(card);
                GameStatus = "Player drew a card";
            }
        }
    }

    public void PlayCard(int cardIndex)
    {
        if (!GameOver && cardIndex >= 0 && cardIndex < PlayerHand.Count)
        {
            var card = PlayerHand[cardIndex];
            PlayerHand.RemoveAt(cardIndex);
            PlayedCards.Add(card);
            PlayerScore += (int)card.Rank;
            GameStatus = $"Played {card.DisplayName}";
        }
    }

    public void DealerTurn()
    {
        if (!GameOver && DealerHand.Count > 0)
        {
            // Simple AI - play highest card
            var highestCard = DealerHand.OrderByDescending(c => (int)c.Rank).First();
            DealerHand.Remove(highestCard);
            PlayedCards.Add(highestCard);
            DealerScore += (int)highestCard.Rank;
            GameStatus = $"Dealer played {highestCard.DisplayName}";
        }
    }

    public void CheckWinCondition()
    {
        if (PlayerHand.Count == 0 || DealerHand.Count == 0)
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