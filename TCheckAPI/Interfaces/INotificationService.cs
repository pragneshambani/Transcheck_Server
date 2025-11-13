namespace TCheckAPI.Interfaces
{
    public interface INotificationService
    {
        Task<bool> SendAsync(string to, string subject, string body);
        Task<bool> SendWelcomeMessageAsync(string email);
    }
}
