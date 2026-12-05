using Microsoft.EntityFrameworkCore;
namespace lab7_new
{
    public class ReviewsDBContext: DbContext
    {
        public DbSet<Review> Reviews { get; set; }

    public ReviewsDBContext(DbContextOptions<ReviewsDBContext> options) : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=reviews.db");
        }
    }
}