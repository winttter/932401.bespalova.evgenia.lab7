using System.ComponentModel.DataAnnotations;

public class Review
{
    [Key]
    public int id { get; set; }
    public int product_id { get; set; }
    public int rating { get; set; }
    public string? comment { get; set; }
    public DateTime created_at { get; set; }
}