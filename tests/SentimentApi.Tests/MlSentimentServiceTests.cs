using Microsoft.Extensions.Configuration;
using SentimentApi.Services;
using Xunit;

namespace SentimentApi.Tests
{
    public class MlSentimentServiceTests
    {
        [Fact]
        public void Predict_ReturnsLabel()
        {
            var config = new ConfigurationBuilder().Build();
            var svc = new MlSentimentService(config);

            var p1 = svc.Predict("Este producto es excelente, me encanta");
            var p2 = svc.Predict("Tiene un defecto y es terrible");
            var p3 = svc.Predict("No está mal, podría mejorar");

            Assert.Contains(p1, new[] { "positivo", "neutral" });
            Assert.Contains(p2, new[] { "negativo", "neutral" });
            Assert.Contains(p3, new[] { "neutral", "positivo", "negativo" });
        }
    }
}
