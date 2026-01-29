using SentimentApi.Services;
using Xunit;

namespace SentimentApi.Tests
{
    public class SentimentAnalyzerTests
    {
        [Theory]
        [InlineData("Este producto es excelente, lo amo", "positivo")]
        [InlineData("Tiene un defecto y es terrible", "negativo")]
        [InlineData("No está mal, pero podría mejorar", "neutral")]
        public void Analyze_ReturnsExpectedSentiment(string text, string expected)
        {
            var analyzer = new SentimentAnalyzer();
            var result = analyzer.Analyze(text);
            Assert.Equal(expected, result);
        }
    }
}