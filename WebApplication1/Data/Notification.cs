using WebApplication1.Data;

namespace Coopzakat.Data
{
    public class Notification
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsRead { get; set; } = false;
       /* public User? user { get; set; }
        public String? UserId { get; set; }*/
    }
}
