using Domain;
using Npgsql;

public class UserService : ApplicationDB_Context
{
    public void AddUser(User user)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"insert into users(username, email, phone)
                      values (@username, @email, @phone)";

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@username", user.Username ?? "");
        cmd.Parameters.AddWithValue("@email", user.Email ?? "");
        cmd.Parameters.AddWithValue("@phone", user.Phone ?? "");

        cmd.ExecuteNonQuery();
    }

    public void GetUsers()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "select * from users";
        using var cmd = new NpgsqlCommand(query, conn);
        using var res = cmd.ExecuteReader();

        while (res.Read())
        {
            Console.WriteLine(
                $"{res["id"]} -- {res["username"]} -- {res["email"]} -- {res["phone"]}"
            );
        }
    }

    public string UpdateUser(int UserId, string newPhone)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"update users 
                      set phone = @phone 
                      where id = @id";

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@phone", newPhone);
        cmd.Parameters.AddWithValue("@id", UserId);

        var rows = cmd.ExecuteNonQuery();

        return rows == 0 ? "User not found" : "User updated successfully";
    }

    public string DeleteUser(int id)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "delete from users where id = @id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@id", id);

        var rows = cmd.ExecuteNonQuery();

        return rows == 0 ? "User not found" : "User deleted successfully";
    }
}
