namespace Coopzakat.Model
{
    public class PasswordResetToken
    {
        public int UserId { get; set; }
        public string Token { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
