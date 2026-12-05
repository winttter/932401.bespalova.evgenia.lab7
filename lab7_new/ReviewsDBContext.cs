using Microsoft.EntityFrameworkCore;
namespace lab7_new.Models
{
    public class ReviewsDBContext: DbContext
    {
        public DbSet<Review> Reviews { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=reviews.db");
        }
    }
}