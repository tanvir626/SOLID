public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
}

public class UserService
{
    public void Register(User user)
    {
        // Save user logic (just simulation)
        Console.WriteLine($"User {user.Name} registered.");
    }
}

public class EmailService
{
    public void SendWelcomeEmail(string email)
    {
        Console.WriteLine($"Welcome email sent to {email}");
    }
}

class Program
{
    static void Main()
    {
        var user = new User { Name = "Alice", Email = "alice@example.com" };
       
        var userService = new UserService();
        var emailService = new EmailService();

        userService.Register(user);
        emailService.SendWelcomeEmail(user.Email);
    }
}