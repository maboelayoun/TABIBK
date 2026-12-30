namespace TABIBK.Models.Responses
{
    public class LoginResponse
    {
        public int UserId { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string FullName { get; set; }
        public int Role { get; set; }
    }
}
