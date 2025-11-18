
// // Example 1
// public class DatabaseConnection
// {
//     public DatabaseConnection(string connectionString)
//     {
//         //.......................................
//     }
// }
//

// //Example 2
// public class Request
// {
//
//
// public Request(string url, string token)
// {
//     Url = url;
//     Token = token;
// }

// }
//
// public class User
// {
//     private string password;
//
//     public void SetPassword(string pwd)
//     {
//         if (pwd.Length >= 8)
//             password = pwd;
//     }
// }

public class Character
{
    private int health;

    public void TakeDamage(int dmg)
    {
        health -= dmg;
        if (health < 0) health = 0;
    }
}

