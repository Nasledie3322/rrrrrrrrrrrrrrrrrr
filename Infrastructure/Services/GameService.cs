using Domain;
using Npgsql;
using NpgsqlTypes;

public class GameService : ApplicationDB_Context
{
   public void AddGame(Game game)
{
    using var conn = new NpgsqlConnection(connString);
    conn.Open();
    var query = @"insert into games(name, genre, realese_date) values (@name, @genre, @date)";
    using var cmd = new NpgsqlCommand(query, conn);
    cmd.Parameters.AddWithValue("@name", game.name);
    cmd.Parameters.AddWithValue("@genre", game.genre);
    cmd.Parameters.AddWithValue("@date", game.realese_date);
    cmd.ExecuteNonQuery();
}

    public void GetGames()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = $"select * from games";
        var cmd =new NpgsqlCommand(query,conn);
        var res = cmd.ExecuteReader();
        while (res.Read())
        {
            System.Console.WriteLine($"{res["id"]}--{res["name"]}--{res["genre"]}--{res["platform_id"]}--{res["user_id"]}--{res["realese_date"]}");
        }
    }
   public bool DeleteGame(int gameId)
{
    using var conn = new NpgsqlConnection(connString);
    conn.Open();

    var query = "delete from games where id = @id";
    using var cmd = new NpgsqlCommand(query, conn);
    cmd.Parameters.AddWithValue("@id", gameId);

    return cmd.ExecuteNonQuery() > 0;
}

}
