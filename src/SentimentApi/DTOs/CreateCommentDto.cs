namespace SentimentApi.DTOs
{
    using System.Text.Json.Serialization;

    public class CreateCommentDto
    {
        [JsonPropertyName("product_id")]
        public string ProductId { get; set; } = string.Empty;

        [JsonPropertyName("user_id")]
        public string UserId { get; set; } = string.Empty;

        [JsonPropertyName("comment_text")]
        public string CommentText { get; set; } = string.Empty;
    }
}