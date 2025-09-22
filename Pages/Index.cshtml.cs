using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CardGame.Models;

namespace CardGame.Pages;

public class IndexModel : PageModel
{
    public GameState GameState { get; set; }

    public IndexModel()
    {
        // Initialize with a new game state
        GameState = new GameState();
    }

    public void OnGet()
    {
        // Check if we have a game state in session
        var gameStateJson = HttpContext.Session.GetString("GameState");
        if (string.IsNullOrEmpty(gameStateJson))
        {
            GameState = new GameState();
            GameState.StartNewGame();
            SaveGameState();
        }
        else
        {
            GameState = System.Text.Json.JsonSerializer.Deserialize<GameState>(gameStateJson) ?? new GameState();
        }
    }

    public IActionResult OnPostNewGame()
    {
        GameState = new GameState();
        GameState.StartNewGame();
        SaveGameState();
        return RedirectToPage();
    }

    public IActionResult OnPostDrawCard()
    {
        LoadGameState();
        GameState.PlayerDrawCard();
        SaveGameState();
        return RedirectToPage();
    }

    public IActionResult OnPostPlayCard(int cardIndex)
    {
        LoadGameState();
        GameState.PlayCard(cardIndex);
        GameState.CheckWinCondition();
        SaveGameState();
        return RedirectToPage();
    }

    public IActionResult OnPostDealerTurn()
    {
        LoadGameState();
        GameState.DealerTurn();
        GameState.CheckWinCondition();
        SaveGameState();
        return RedirectToPage();
    }

    private void LoadGameState()
    {
        var gameStateJson = HttpContext.Session.GetString("GameState");
        if (!string.IsNullOrEmpty(gameStateJson))
        {
            GameState = System.Text.Json.JsonSerializer.Deserialize<GameState>(gameStateJson) ?? new GameState();
        }
        else
        {
            GameState = new GameState();
            GameState.StartNewGame();
        }
    }

    private void SaveGameState()
    {
        var gameStateJson = System.Text.Json.JsonSerializer.Serialize(GameState);
        HttpContext.Session.SetString("GameState", gameStateJson);
    }
}