namespace BadWordsAPI.ML
{
    public class CommentData
    {
        public string? Text { get; set; }
        public float Label { get; set; }  // Puedes ignorar Label en la predicción, pero se usa en entrenamiento
    }

    public class CommentPrediction
    {
        public float Score { get; set; }
    }
}
