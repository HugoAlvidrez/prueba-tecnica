namespace SentimentApi.Services
{
    public class SentimentAnalyzer
    {
        private readonly string[] positive = new[] { "excelente", "genial", "fantástico", "bueno", "increíble" };
        private readonly string[] negative = new[] { "malo", "terrible", "problema", "defecto", "horrible" };

        public string Analyze(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "neutral";
            var lower = text.ToLowerInvariant();
            foreach (var p in positive)
            {
                if (lower.Contains(p)) return "positivo";
            }
            foreach (var n in negative)
            {
                if (lower.Contains(n)) return "negativo";
            }
            return "neutral";
        }
    }
}