namespace Bookify.Models
{
    public class Favorite
    {
        public int FavoriteId { get; set; }
        public int UserId { get; set; }
        public int BusinessId { get; set; }
        public User User { get; set; } = null!;
        public Business Business { get; set; } = null!;
    }
}