using Domain;
using Npgsql;

public class PlatformService : ApplicationDB_Context
{
    public void AddPlatform(Platform platform)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "insert into platforms(name, price) values(@name, @price)";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@name", platform.Name);
        cmd.Parameters.AddWithValue("@price", platform.Price);

        cmd.ExecuteNonQuery();
    }

    public void GetPlatform(Platform platform)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "select * from platforms";
        using var cmd = new NpgsqlCommand(query, conn);
        using var res = cmd.ExecuteReader();

        while (res.Read())
        {
            Console.WriteLine($"{res["id"]}--{res["name"]}--{res["price"]}");
        }
    }

    public string UpdatePlatform(int PlatformId, int newPrice)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "update platforms set price = @price where id = @id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@price", newPrice);
        cmd.Parameters.AddWithValue("@id", PlatformId);

        var res = cmd.ExecuteNonQuery();
        return res == 0 ? "can't update platform" : "Platform update successfully";
    }

    public string DeletePlatform(int PlatformId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "delete from platforms where id = @id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@id", PlatformId);

        var res = cmd.ExecuteNonQuery();
        return res == 0 ? "Can't delete platfomr" : "Platfrom update successfully";
    }
}
