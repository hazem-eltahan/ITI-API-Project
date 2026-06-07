using System.ComponentModel.DataAnnotations;

namespace ECommerceAPI.BLL
{
    public class RegisterDto
    {
        [Required] public required string FirstName { get; set; }
        [Required] public required string LastName { get; set; }
        [Required][EmailAddress] public required string Email { get; set; }
        [Required] public required string Password { get; set; }
    }

    public record LoginDto(string Email, string Password);

    public record TokenDto(string Token, int DurationInMinutes, string TokenType = "Bearer");
}
