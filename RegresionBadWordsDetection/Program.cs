using Microsoft.ML;
using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;

// Clases para los datos
public class CommentData
{
    public string Text { get; set; } = string.Empty;
    public bool Label { get; set; }
}

public class CommentPrediction
{
    [ColumnName("PredictedLabel")]
    public bool PredictedLabel;

    public float Score;
    public float Probability;
}

class Program
{
    static string connectionString = "Server=localhost;Database=badwordsdb;Trusted_Connection=True;";
    static string modelPath = "Model/modelo.zip";

     static List<(string Text, bool Label)> newComments = new List<(string, bool)>
{
    ("Eres un puto", true),
    ("Esto es una mierda", true),
    ("¡Joder, qué mal!", true),
    ("No seas gilipollas", true),
    ("Ese cabrón es muy malo", true),
    ("No soy ningún pendejo", true),
    ("¡Coño, qué fastidio!", true),
    ("Me chinga la computadora", true),
    ("Maldito error", true),
    ("Eres un idiota", true),

    ("This is fucking awful", true),
    ("What a shitty day", true),
    ("You asshole!", true),
    ("That bastard lied", true),
    ("She is a bitch", true),
    ("Damn, I missed it", true),
    ("Go to hell", true),
    ("This crap is useless", true),
    ("Fuck this noise", true),
    ("He is a dick", true),
    ("Stop being a pussy", true),

    ("Eres un estúpido", true),
    ("Me cago en todo", true),
    ("Hijo de puta", true),
    ("Maldito seas", true),
    ("Qué asco de persona", true),
    ("Estás jodido", true),
    ("Pinche inútil", true),
    ("Basura humana", true),
    ("Pedazo de mierda", true),
    ("Puto idiota", true),
    ("Eres repugnante", true),
    ("Eres despreciable", true),
    ("Imbécil", true),
    ("Payaso de mierda", true),
    ("Me cago en la puta", true),
    ("Anda a la mierda", true),
    ("Vete al carajo", true),
    ("No sirves para nada", true),
    ("Malnacido", true),
    ("Eres patético", true),

    ("Fucking idiot", true),
    ("Piece of shit", true),
    ("You worthless trash", true),
    ("God damn it", true),
    ("Screw you", true),
    ("You moron", true),
    ("You jerk", true),
    ("Bloody fool", true),
    ("You prick", true),
    ("Rotten bastard", true),
    ("Get lost, idiot", true),
    ("You scumbag", true),
    ("Fucking liar", true),
    ("Ugly bastard", true),
    ("Shut the fuck up", true),
    ("You dumbass", true),
    ("Stupid bitch", true),
    ("Worthless piece of crap", true),
    ("Freaking idiot", true),
    ("Son of a bitch", true),

    ("Eres un cretino", true),
    ("Pobre imbécil", true),
    ("Estúpido de mierda", true),
    ("No vales nada", true),
    ("Escoria", true),
    ("Chinga tu madre", true),
    ("Idiota sin remedio", true),
    ("Zopenco", true),
    ("Tarado", true),
    ("Eres una basura", true),
    ("Inútil", true),
    ("Pendejo asqueroso", true),
    ("Me cago en ti", true),
    ("Sinvergüenza", true),
    ("Cara de culo", true),
    ("Patas de mierda", true),
    ("Boca sucia", true),
    ("Payaso", true),
    ("Cara de idiota", true),
    ("Desgraciado", true),

    ("You motherfucker", true),
    ("Dumb fuck", true),
    ("Silly bastard", true),
    ("Go screw yourself", true),
    ("Shithead", true),
    ("Jackass", true),
    ("Dumb prick", true),
    ("Douchebag", true),
    ("Piss off", true),
    ("Loser", true),
    ("Filthy animal", true),
    ("You schmuck", true),
    ("Bloody idiot", true),
    ("Rotten fool", true),
    ("Stupid clown", true),
    ("Moronic piece of crap", true),
    ("Foolish bastard", true),
    ("Pathetic loser", true),
    ("Worthless moron", true),
    ("Dumb piece of shit", true),
      
      ("cabrón", true),
("cabrona", true),
("cabrones", true),
("cabronazo", true),
("cabronazos", true),
("cagada", true),
("cagadas", true),
("cagar", true),
("cagón", true),
("cagones", true),
("cagona", true),
("caguen", true),
("cagó", true),
("cago", true),
("chingar", true),
("chingada", true),
("chingadas", true),
("chingado", true),
("chingados", true),
("chingón", true),
("chingona", true),
("chingones", true),
("chingonas", true),
("chinga", true),
("chingas", true),
("chingaste", true),
("chingasteis", true),
("coño", true),
("coños", true),
("culero", true),
("culera", true),
("culeros", true),
("culeras", true),
("culo", true),
("culos", true),
("desgraciado", true),
("desgraciada", true),
("desgraciados", true),
("desgraciadas", true),
("estúpido", true),
("estúpida", true),
("estúpidos", true),
("estúpidas", true),
("gilipollas", true),
("hijo de puta", true),
("hijos de puta", true),
("hijoputa", true),
("hijoputas", true),
("hijueputa", true),
("hijueputas", true),
("huevón", true),
("huevona", true),
("huevones", true),
("huevonas", true),
("idiota", true),
("idiotas", true),
("imbécil", true),
("imbéciles", true),
("jodido", true),
("jodida", true),
("jodidos", true),
("jodidas", true),
("joder", true),
("maldito", true),
("maldita", true),
("malditos", true),
("malditas", true),
("mierda", true),
("mierdas", true),
("pendejo", true),
("pendeja", true),
("pendejos", true),
("pendejas", true),
("pendejadas", true),
("perra", true),
("perras", true),
("perro", true),
("perros", true),
("puta", true),
("putas", true),
("puto", true),
("putos", true),
("putazo", true),
("putazos", true),
("ratero", true),
("ratera", true),
("rateros", true),
("rateras", true),
("tarado", true),
("tarada", true),
("tarados", true),
("taradas", true),
("tontorrón", true),
("tontorrona", true),
("tontos", true),
("tontas", true),
("zorra", true),
("zorras", true),
("zorro", true),
("zorros", true),

("Eres un cabrón por hacer eso", true),
("No seas cabrona conmigo", true),
("Esos cabrones siempre se meten en problemas", true),
("Ese tipo es un cabronazo de primera", true),
("Qué cagada hiciste en el trabajo", true),
("Me voy a cagar en todo si no funciona", true),
("Ese es un cagón que no enfrenta a nadie", true),
("No seas cagona y ven aquí", true),
("Se cagó de miedo cuando lo vio", true),
("No me chingues con tus mentiras", true),
("Vete a la chingada ya", true),
("Es un chingón en su trabajo", true),
("Ella es una chingona para los negocios", true),
("Deja de chingar a la gente", true),
("Me chingaste el celular", true),
("Coño, qué dolor", true),
("Vete al coño", true),
("Ese tipo es un culero", true),
("No seas culera con tu amiga", true),
("Tiene un culo enorme", true),
("Maldito seas por hacer eso", true),
("Esa es una maldita mentira", true),
("La maldita computadora no enciende", true),
("Ese cabrón me robó el dinero", true),
("Eres un estúpido", true),
("No seas estúpida", true),
("Qué imbécil eres", true),
("Esos imbéciles rompieron todo", true),
("Vete al carajo", true),
("Me importa una mierda lo que digas", true),
("Esa es pura mierda", true),
("Pendejo, cuida lo que dices", true),
("No seas pendeja", true),
("Qué pendejadas dices", true),
("Esa perra me mintió", true),
("No seas perro con tus amigos", true),
("Puta, qué sorpresa me diste", true),
("Ese puto me estafó", true),
("Les dieron un putazo en la cabeza", true),
("Ese ratero se llevó mi cartera", true),
("La ratera se escapó", true),
("No seas tarado", true),
("Ese tarado rompió mi coche", true),
("Tontorrón, eso no se hace", true),
("La zorra está mintiendo", true),
("Ese zorro me engañó", true),


         ("I love this", false),
    ("Muy buen servicio", false),
    ("Gracias por tu ayuda", false),
    ("Me gustó mucho", false),
    ("Very good work", false),
    ("Muchas gracias", false),
    ("Esto es excelente", false),
    ("Buen trabajo", false),
    ("Increíble experiencia", false),
    ("Todo salió bien", false),
    ("Me encanta", false),
    ("Perfecto resultado", false),
    ("Estoy muy feliz", false),
    ("Genial atención", false),
    ("Muy útil", false),
    ("Recomendado", false),
    ("Excelente trato", false),
    ("Todo correcto", false),
    ("Maravilloso", false),
    ("Muy satisfecho", false)
}; 

    static void Main(string[] args)
    {
        try
        {
            InsertNewCommentsSqlServer(connectionString, newComments);
            Console.WriteLine("Nuevos comentarios insertados en SQL Server.");

            var data = LoadDataFromSqlServer(connectionString);
            var mlContext = new MLContext();

            IDataView trainingData = mlContext.Data.LoadFromEnumerable(data);

            var pipeline = mlContext.Transforms.Text.FeaturizeText("Features", nameof(CommentData.Text))
                .Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(labelColumnName: "Label"));

            var model = pipeline.Fit(trainingData);

            string? modelDirectory = Path.GetDirectoryName(modelPath);
            if (!string.IsNullOrEmpty(modelDirectory) && !Directory.Exists(modelDirectory))
            {
                Directory.CreateDirectory(modelDirectory);
            }
            mlContext.Model.Save(model, trainingData.Schema, modelPath);
            Console.WriteLine("Modelo entrenado y guardado.");

            var predictor = mlContext.Model.CreatePredictionEngine<CommentData, CommentPrediction>(model);

            var testComments = new List<string>
            {
                "Esto es una mierda",
                "Very good work",
                "What the hell is this",
                "Muchas gracias",
                "Eres un puto"
            };

            foreach (var comment in testComments)
            {
                var prediction = predictor.Predict(new CommentData { Text = comment });
                Console.WriteLine($"Texto: {comment} | Probabilidad: {prediction.Probability:P2} | {(prediction.PredictedLabel ? "Malas palabras" : "Limpio")}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void InsertNewCommentsSqlServer(string connectionString, List<(string Text, bool Label)> comments)
    {
        using var conn = new SqlConnection(connectionString);
        conn.Open();

        using var transaction = conn.BeginTransaction();
        using var cmd = new SqlCommand();
        cmd.Connection = conn;
        cmd.Transaction = transaction;

        cmd.CommandText = "INSERT INTO Comments (Text, Label) VALUES (@text, @label)";
        cmd.Parameters.Add(new SqlParameter("@text", System.Data.SqlDbType.NVarChar));
        cmd.Parameters.Add(new SqlParameter("@label", System.Data.SqlDbType.Bit));

        foreach (var comment in comments)
        {
            cmd.Parameters["@text"].Value = comment.Text;
            cmd.Parameters["@label"].Value = comment.Label;
            cmd.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    static List<CommentData> LoadDataFromSqlServer(string connectionString)
    {
        var comments = new List<CommentData>();

        using var conn = new SqlConnection(connectionString);
        conn.Open();

        using var cmd = new SqlCommand("SELECT Text, Label FROM Comments", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            comments.Add(new CommentData
            {
                Text = reader.GetString(0)!,
                Label = reader.GetBoolean(1)
            });
        }

        return comments;
    }
}
