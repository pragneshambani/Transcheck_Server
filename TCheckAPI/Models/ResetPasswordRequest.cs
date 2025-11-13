namespace TCheckAPI.Models
{
    public class ResetPasswordRequest
    {
        public string Email { get; set; }       // optional if token includes email
        public string NewPassword { get; set; }
        public string Data { get; set; }
    }
}
