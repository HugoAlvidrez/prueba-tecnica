using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SentimentApi.Data;
using SentimentApi.DTOs;
using SentimentApi.Models;
using SentimentApi.Services;

namespace SentimentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly SentimentAnalyzer _analyzer;
        private readonly MlSentimentService _mlService;
        public CommentsController(AppDbContext db, SentimentAnalyzer analyzer, MlSentimentService mlService)
        {
            _db = db;
            _analyzer = analyzer;
            _mlService = mlService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateCommentDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.CommentText)) return BadRequest();
            // Prefer ML model prediction, fallback to rule-based analyzer
            var sentiment = _mlService?.Predict(dto.CommentText) ?? _analyzer.Analyze(dto.CommentText);
            var comment = new Comment
            {
                ProductId = dto.ProductId,
                UserId = dto.UserId,
                CommentText = dto.CommentText,
                Sentiment = sentiment,
                CreatedAt = DateTime.UtcNow
            };
            _db.Comments.Add(comment);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = comment.Id }, comment);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery(Name = "product_id")] string? productId, [FromQuery(Name = "sentiment")] string? sentiment)
        {
            var q = _db.Comments.AsQueryable();
            if (!string.IsNullOrWhiteSpace(productId)) q = q.Where(c => c.ProductId == productId);
            if (!string.IsNullOrWhiteSpace(sentiment)) q = q.Where(c => c.Sentiment == sentiment);
            var list = await q.OrderByDescending(c => c.CreatedAt).ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var c = await _db.Comments.FindAsync(id);
            if (c == null) return NotFound();
            return Ok(c);
        }

        [HttpGet("/api/sentiment-summary")]
        public async Task<IActionResult> SentimentSummary()
        {
            var total = await _db.Comments.CountAsync();
            var pos = await _db.Comments.CountAsync(c => c.Sentiment == "positivo");
            var neg = await _db.Comments.CountAsync(c => c.Sentiment == "negativo");
            var neu = await _db.Comments.CountAsync(c => c.Sentiment == "neutral");
            return Ok(new { total_comments = total, sentiment_counts = new { positivo = pos, negativo = neg, neutral = neu } });
        }
    }
}