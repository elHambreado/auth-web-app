using AuthWebApp.Models;

namespace AuthWebApp.Services;

public class AuthService
{
    private List<User> _users = new List<User>
    {
        new User { Username = "admin", Password = "admin123" },
        new User { Username = "user", Password = "user123" }
    };

    public bool ValidateUser(string username, string password)
    {
        return _users.Any(u => u.Username == username && u.Password == password);
    }
}