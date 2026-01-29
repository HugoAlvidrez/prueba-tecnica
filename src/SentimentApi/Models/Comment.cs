using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SentimentApi.Models
{
    [Table("Comments")]
    public class Comment
    {
    [Key]
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [Required]
    [JsonPropertyName("product_id")]
    public string ProductId { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("user_id")]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("comment_text")]
    public string CommentText { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("sentiment")]
    public string Sentiment { get; set; } = "neutral";

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}