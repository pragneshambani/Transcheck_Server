using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Crypto.Generators;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Web;
using TCheckAPI.Interfaces;
using TCheckAPI.Models;
using TCheckAPI.Util;


namespace TCheckAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _config;
        private readonly INotificationService _emailService;

        public AuthController(UserManager<ApplicationUser> userManager, IConfiguration config,  INotificationService emailService)
        {
            _userManager = userManager;
            _config = config;
            _emailService = emailService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            var user = new ApplicationUser { UserName = model.Username, Email = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _emailService.SendWelcomeMessageAsync(model.Email);
                return Ok(new { message = "User created successfully" });
            }
                

            return BadRequest(result.Errors);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            var user = await _userManager.FindByNameAsync(model.Username);
            if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
            {
                var claims = new[]
                {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddHours(1),
                    signingCredentials: creds
                );

                return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token), expiration = token.ValidTo });
            }
            return Unauthorized();
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] Models.ForgotPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user != null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var encryptionKey = _config["Encryption:Key"];

                var expiresAt = DateTime.UtcNow.AddMinutes(20);

                var dataToEncrypt = $"{user.Email}|{token}|{expiresAt:o}"; // ISO 8601 format
                var encryptedData = EncryptionHelper.Encrypt(dataToEncrypt, encryptionKey);

                var frontendBaseUrl = _config["Frontend:BaseUrl"];
                var resetLink = $"{frontendBaseUrl}/reset-password?data={Uri.EscapeDataString(encryptedData)}";
                
                var emailBody = $"Click <a href='{resetLink}'>here</a> to reset your password.";
                await _emailService.SendAsync(user.Email, "Password Reset", emailBody);
            }
            else
            {
                // Log the incident of non-existing email request for monitoring
            }
            return Ok(new { message = "Password reset link has been sent to your email." });
        }

        // STEP 1: User clicks reset link
        [HttpGet("reset-password")]
        public IActionResult ResetPassword(string token, string email)
        {
            if (token == null || email == null)
                return BadRequest("Invalid password reset token");

            // Pass token and email back to UI form
            return Ok(new { email, token });
        }

        // STEP 2: User submits new password
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] Models.ResetPasswordRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid request");

            var decryptionKey = _config["Encryption:Key"];
            var decryptedData = EncryptionHelper.Decrypt(model.Data, decryptionKey);

            // Split the decrypted string by '|'
            var parts = decryptedData.Split('|');

            // Basic validation
            if (parts.Length != 3)
                throw new InvalidOperationException("Invalid encrypted data format.");

            // Extract individual values
            string email = parts[0];
            string token = parts[1];
            DateTime expiresAt = DateTime.Parse(parts[2], null, System.Globalization.DateTimeStyles.RoundtripKind);

            if (expiresAt < DateTime.UtcNow)
                return BadRequest("Token is expired");

            if (email != model.Email) //someone used other's reset link to reset his password
                return BadRequest("Failed to reset password");

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return BadRequest("User not found");

            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

            if (result.Succeeded)
                return Ok("Password has been reset successfully.");

            return BadRequest(result.Errors);
        }
    }

    public record RegisterModel(string Username, string Email, string Password);
    public record LoginModel(string Username, string Password);
}