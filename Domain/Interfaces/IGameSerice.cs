using Domain;

public interface IGameService
{
    void AddGame(Game game);
    void GetGames();
    bool DeleteGame(int id);
    
}

