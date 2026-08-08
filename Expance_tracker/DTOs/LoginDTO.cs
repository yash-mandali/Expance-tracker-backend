namespace Expance_tracker.DTOs
{
    public class LoginDTO
    {
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        
    }
    public class LoginResponseDto
    {
        public int UserId { get; set; }
        public string Email { get; set; }

    }

}
