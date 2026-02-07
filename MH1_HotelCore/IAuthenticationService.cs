public interface IAuthenticationService
{
    Task<bool> AuthenticateUser(string username, string password);
}
