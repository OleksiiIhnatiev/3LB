using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using Microsoft.ML.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy.WithOrigins("http://localhost:4200") 
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddSingleton<AnomalyService>();

var app = builder.Build();

app.UseCors("AllowAngular");
app.MapControllers();
app.Run();

public class TransactionData
{
    public float GasUsed { get; set; }
    public float EthValue { get; set; }
    public float TimeOfDay { get; set; }
}

public class Prediction
{
    public float Score { get; set; }
}

public class CheckRequest
{
    public string CertificateId { get; set; } = "";
}

public class AnomalyService
{
    private readonly MLContext _mlContext;
    private readonly PredictionEngine<TransactionData, Prediction> _predictionEngine;

    public AnomalyService()
    {
        _mlContext = new MLContext();

        var data = new List<TransactionData>();
        var rand = new Random();
        for (int i = 0; i < 500; i++)
        {
            data.Add(new TransactionData
            {
                GasUsed = rand.Next(20000, 60000),
                EthValue = (float)rand.NextDouble(),
                TimeOfDay = rand.Next(8, 20)
            });
        }
        var dataView = _mlContext.Data.LoadFromEnumerable(data);

        var pipeline = _mlContext.Transforms.Concatenate("Features", "GasUsed", "EthValue", "TimeOfDay")
            .Append(_mlContext.Transforms.NormalizeMinMax("Features"))
            .Append(_mlContext.AnomalyDetection.Trainers.RandomizedPca(featureColumnName: "Features", rank: 2, ensureZeroMean: true));

        var model = pipeline.Fit(dataView);
        _predictionEngine = _mlContext.Model.CreatePredictionEngine<TransactionData, Prediction>(model);
    }

    public float CheckAnomaly(float gas)
    {
        var input = new TransactionData { GasUsed = gas, EthValue = 0.5f, TimeOfDay = 12 };
        var result = _predictionEngine.Predict(input);
        return result.Score;
    }
}