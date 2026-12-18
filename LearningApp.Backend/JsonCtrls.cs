using System.IO;
using System.IO.Pipelines;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;
using static LearningApp.Backend.Infrastructure.DatabaseClient;
using LearningApp.Backend.Domain;
using System.Text;

/* JsonDocument (read-only)	    JsonNode (modifiable)
 * JsonElement (Object)	        JsonObject
 * JsonElement (Array)	        JsonArray
 * JsonElement	                JsonNode
 * JsonProperty	                KeyValuePair<string, JsonNode?>
 * JsonElement (String)	        JsonValue
 * JsonElement (Number)	        JsonValue
 * JsonElement (True/False)	    JsonValue
*/

namespace LearningApp.Backend
{
    //JSON Infrastructure

    public class JsonCtrls
    {
        public static T? ReadJsonFromFile<T>(String filenname)
        {
            String jsonString = File.ReadAllText(filenname);
            return JsonSerializer.Deserialize<T>(jsonString);
        }

        public static async Task<T?> ReadJsonFromFileStream<T>(String filename)
        {
            // Static method returning a FileStream
            //using FileStream stream = File.OpenRead(filename);

            // Direct constructor invocation            
            using FileStream stream = new FileStream(filename, FileMode.Open, FileAccess.Read);
            return await JsonSerializer.DeserializeAsync<T>(stream);
        }

        public static T DeepCopy<T>(T obj)
        {
            JsonSerializerOptions jsonOption = new();
            jsonOption.IncludeFields = true;            
            var json = JsonSerializer.Serialize(obj,jsonOption);
            return JsonSerializer.Deserialize<T>(json, jsonOption)!;
        }

        public static List<String> JsonTraining(String filename)
        {       
            string jsonString = File.ReadAllText(filename);
            using JsonDocument jdoc = JsonDocument.Parse(jsonString);

            JsonElement jRoot = jdoc.RootElement;

            return JsonToStringList(jRoot,0);
        }

        public static List<String> JsonToStringList(JsonElement jElement, int indentDepth, String name="")
        {
            List<String> result = new List<String>();
            String indent = new string (' ', indentDepth);

            if (jElement.ValueKind == JsonValueKind.Object) 
            {
                result.Add($"{indent}JsonObject {name} begins:");
                foreach (JsonProperty p in jElement.EnumerateObject())
                {
                    result.AddRange(JsonToStringList(p.Value, indentDepth + 4, p.Name));
                }
                result.Add($"{indent}JsonObject {name} ends.");
            }
            else
            {
                if (jElement.ValueKind == JsonValueKind.Array)
                {
                    result.Add($"{indent}JsonArray {name} begins:");
                    int index = 0;
                    foreach (JsonElement e in jElement.EnumerateArray())
                    {
                        result.AddRange(JsonToStringList(e, indentDepth + 4, $"[{index}]"));
                        index++;
                    }
                    result.Add($"{indent}JsonArray {name} ends.");
                }
                else
                {
                    result.Add($"{indent}{name}: Type -> {jElement.ValueKind}; Content-> {jElement}");
                }
            }
            return result;
        }

        public static List<Question> JsonTrainingEx(String filename, out String report)
        {
            string jsonString = File.ReadAllText(filename);
            using JsonDocument jdoc = JsonDocument.Parse(jsonString);

            JsonElement jRoot = jdoc.RootElement;

            return JsonToQuestions(jRoot, out report); /*JsonToStringList(jRoot, 0, "Root");*/
        }

        public static List<Question> JsonToQuestions(JsonElement jDoc, out String report)
        {
            StringBuilder reportText = new ();
            reportText.AppendLine("asd");
            List<Question> qResult = new List<Question>();
            int countQuestions = 0;
            int countAnswers = 0;

            //for (int i = 0; i < jDoc.GetArrayLength(); i++)
            //{ }
           
            foreach (JsonElement jQuestion in jDoc.EnumerateArray()) //File starts as JSonArray []
            {
                Question rQuestion = new Question();
                countQuestions++;
                countAnswers = 0;
                
                foreach (JsonProperty jQuestionProperty in jQuestion.EnumerateObject()) // Get question objects{}
                {                    
                    if (jQuestionProperty.Value.ValueKind == JsonValueKind.Array) // Get answers array[]
                    {
                        foreach (JsonElement jAnswers in jQuestionProperty.Value.EnumerateArray()) // Get answer objects{}
                        {
                            Answer rAnswer = new Answer();
                            countAnswers++;
                            foreach (JsonProperty jAnswerProperty in jAnswers.EnumerateObject()) // Get answer properties
                            {
                                if (jAnswerProperty.Name == "Caption")
                                    rAnswer.Caption = jAnswerProperty.Value.GetString();
                                if (jAnswerProperty.Name == "IsCorrect")
                                    rAnswer.IsCorrect = jAnswerProperty.Value.GetBoolean();
                            }
                            if (rAnswer.IsValidEntry)
                            {
                                reportText.AppendLine($"    Attempting to add answer{countAnswers}: {rAnswer.Caption}");
                                rQuestion.Answers?.Add(rAnswer);
                            }
                        }
                    }
                    else // Get question properties
                    {
                        if (jQuestionProperty.Name == "Caption")
                        {
                            rQuestion.Caption = jQuestionProperty.Value.GetString();
                            reportText.AppendLine($"Attempting to add question{countQuestions}: {rQuestion.Caption}");
                        }

                        if (jQuestionProperty.Name == "Category")
                        rQuestion.Category = new Category(0,jQuestionProperty.Value.GetString());
                        
                    }
                }
                if (rQuestion.IsValidEntry)
                {
                    reportText.AppendLine($"Question successfully added\n");
                    qResult.Add(rQuestion);
                }
                else reportText.AppendLine($"Question invald and skipped\n");
            }
            reportText.AppendLine($"Questions: {countQuestions} found / {qResult.Count} valid");
            report = reportText.ToString();
            return qResult;
        }

        // Object to be bound by ASP.NET
        public class JsonMessage
        {
            public String Sender { get; set; } = ""; // Redundant, kept for learning purposes
            public String Content { get; set; } = "";

            public JsonMessage(String sender = "Backend", String content = "")
            {
                this.Sender = sender;
                this.Content = content;
            }
        }

        public JsonCtrls()
        {

        }
    }
}