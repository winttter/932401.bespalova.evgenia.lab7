using Microsoft.AspNetCore.Mvc;

namespace lab7_new.Controllers;

[ApiController]
[Route("[controller]")]
public class ReviewController : ControllerBase
{
    private readonly ReviewsDBContext _context;

    public ReviewController(ReviewsDBContext context)
    {
        _context = context;
    }

    [HttpGet("/api/reviews")]
    public ActionResult<IEnumerable<Review>> GetReviews([FromQuery] int? product_id)
    {
        var query = _context.Reviews.AsQueryable();

        if (product_id.HasValue)
        {
            query = query.Where(r => r.product_id == product_id.Value);
        }

        var reviews = query.OrderByDescending(r => r.created_at).ToList();
        return Ok(reviews);
    }

    [HttpPost("/api/reviews")]
    public ActionResult<Review> CreateReview([FromBody] Review review)
    {
        if (review.rating < 1 || review.rating > 5)
        {
            return BadRequest(new { error = "Rating must be between 1 and 5" });
        }
        
        review.created_at = DateTime.UtcNow;
        _context.Reviews.Add(review);
        _context.SaveChanges();
        
        return CreatedAtAction(nameof(GetReviews), new { id = review.id }, review);
    }

    [HttpDelete("/api/reviews/{id}")]
    public ActionResult DeleteReview(int id)
    {
        var review = _context.Reviews.Find(id);
        if (review == null)
        {
            return NotFound();
        }
        
        _context.Reviews.Remove(review);
        _context.SaveChanges();
        
        return NoContent();
    }

    [HttpGet("/api/products/{product_id}/avgRating")]
    public ActionResult GetAverageRating(int product_id)
    {
        var reviews = _context.Reviews.Where(r => r.product_id == product_id).ToList();
        
        if (!reviews.Any())
        {
            return Ok(new { product_id = product_id, average_rating = 0.0, message = "No reviews yet" });
        }

        var averageRating = reviews.Average(r => r.rating);
        
        return Ok(new { product_id = product_id, average_rating = averageRating });
    }
}