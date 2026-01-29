using Microsoft.ML;
using Microsoft.ML.Data;

namespace SentimentApi.Services
{
    public class MlSentimentService
    {
        private readonly string _modelPath;
        private readonly MLContext _mlContext;
        private ITransformer _model;
        private readonly object _lock = new object();

        public MlSentimentService(IConfiguration config)
        {
            _mlContext = new MLContext(seed: 0);
            _modelPath = Path.Combine(AppContext.BaseDirectory, "sentiment_model.zip");

            if (File.Exists(_modelPath))
            {
                using var stream = File.OpenRead(_modelPath);
                _model = _mlContext.Model.Load(stream, out var _);
            }
            else
            {
                TrainAndSave();
            }
        }

        private void TrainAndSave()
        {
            // Small synthetic training dataset - can be extended
            var data = new List<SentimentData>
            {
                new SentimentData { Text = "Este producto es excelente, superó mis expectativas", Label = "positivo" },
                new SentimentData { Text = "Muy bueno y útil", Label = "positivo" },
                new SentimentData { Text = "Me encanta, increíble calidad", Label = "positivo" },
                new SentimentData { Text = "Es malo, tuve un problema", Label = "negativo" },
                new SentimentData { Text = "Terrible experiencia, defectuoso", Label = "negativo" },
                new SentimentData { Text = "No funciona, horrible", Label = "negativo" },
                new SentimentData { Text = "No está mal", Label = "neutral" },
                new SentimentData { Text = "Puede mejorar", Label = "neutral" },
                new SentimentData { Text = "Promedio, nada especial", Label = "neutral" }
            };

            var trainData = _mlContext.Data.LoadFromEnumerable(data);

            var pipeline = _mlContext.Transforms.Conversion.MapValueToKey("Label", "Label")
                .Append(_mlContext.Transforms.Text.FeaturizeText("Features", "Text"))
                .Append(_mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy(labelColumnName: "Label", featureColumnName: "Features"))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            var model = pipeline.Fit(trainData);
            _model = model;

            using var fs = File.OpenWrite(_modelPath);
            _mlContext.Model.Save(model, trainData.Schema, fs);
        }

        public string Predict(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "neutral";

            lock (_lock)
            {
                var predEngine = _mlContext.Model.CreatePredictionEngine<SentimentData, SentimentPrediction>(_model);
                var pred = predEngine.Predict(new SentimentData { Text = text });
                return pred.PredictedLabel ?? "neutral";
            }
        }

        private class SentimentData
        {
            [LoadColumn(0)]
            public string Text { get; set; } = string.Empty;

            [LoadColumn(1)]
            public string Label { get; set; } = string.Empty;
        }

        private class SentimentPrediction
        {
            [ColumnName("PredictedLabel")]
            public string? PredictedLabel { get; set; }

            public float[]? Score { get; set; }
        }
    }
}
