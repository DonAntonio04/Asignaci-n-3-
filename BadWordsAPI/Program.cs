using Microsoft.ML;
using BadWordsAPI.ML; // o el namespace que uses para tus modelos

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();

var app = builder.Build();

app.UseCors(policy => policy
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

// Carga modelo ML.NET
var mlContext = new MLContext();
var modelPath = Path.Combine(AppContext.BaseDirectory, "Model", "modelo.zip");
DataViewSchema schema;
var model = mlContext.Model.Load(modelPath, out schema);
var predictor = mlContext.Model.CreatePredictionEngine<CommentData, CommentPrediction>(model);

// Endpoint POST /predict
app.MapPost("/predict", (CommentData input) =>
{
    var prediction = predictor.Predict(input);
    return Results.Ok(new
    {
        text = input.Text,
        score = prediction.Score,
        result = prediction.Score > 0.5 ? "Malas palabras" : "Limpio"
    });
});

app.Run();
