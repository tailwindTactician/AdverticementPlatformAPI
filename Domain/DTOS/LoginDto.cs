namespace Application.DTOs
{
    public class LoginDto
    {
        public string UserName { get; set; } 
        
        public string Password { get; set; } = string.Empty;
        public string Username { get; set; }
    }
}