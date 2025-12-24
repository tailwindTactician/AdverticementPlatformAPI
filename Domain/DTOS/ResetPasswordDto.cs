using System.ComponentModel.DataAnnotations;
namespace Domain.Dtos
{
    public class ResetPasswordDto
    {
        public string Token { get; set; } = string.Empty;
        
        public string Email { get; set; } = string.Empty;

      
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}