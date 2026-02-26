using System;

public interface IAuthenticationService
{
    bool AuthenticateUser(string username, string password);
    bool AuthorizeUser(string username, string role);
}
public class BasicAuthenticationService : IAuthenticationService
{
    private string savedUser = "admin";
    private string savedPass = "12345";
    private string savedRole = "Manager";

    public bool AuthenticateUser(string username, string password)
    {
        return (username == savedUser && password == savedPass);
    }

    public bool AuthorizeUser(string username, string role)
    {
        return (username == savedUser && role == savedRole);
    }
}
class Program
{
    static void Main()
    {
        IAuthenticationService authService = new BasicAuthenticationService();

        Console.WriteLine("--- Testing Authentication (Login) ---");
        bool isLoginSuccess = authService.AuthenticateUser("admin", "12345");
        Console.WriteLine($"Is login successful? {isLoginSuccess}");

        Console.WriteLine("\n--- Testing Authorization (Roles) ---");
        bool hasAccess = authService.AuthorizeUser("admin", "Manager");
        Console.WriteLine($"Does user have Manager access? {hasAccess}");
    }
}