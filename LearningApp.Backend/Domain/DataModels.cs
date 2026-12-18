using System.Text.Json;
using System.Text.Json.Serialization;

namespace LearningApp.Backend.Domain
{
    public interface IDbEntry
    {
        bool IsValidEntry { get; }
        String StatusText { get; } 
        String? Caption { get; set; }

    }

    public class Answer : IDbEntry
    {
        public int ID { get; set; }
        public String? Caption { get; set; }
        public bool? IsCorrect { get; set; }
        public int Slot {  get; set; }
        [JsonIgnore]
        public int Question_ID { get; set; }
        [JsonIgnore] // Ignore next extry, when using: System.Text.Json.Serialization
        public Boolean IsValidEntry => !string.IsNullOrWhiteSpace(Caption) && IsCorrect != null;
        [JsonIgnore]
        public String StatusText => IsValidEntry ? $"Valid answer: {Caption}" : "Invalid answer";

        public Answer(String? caption, bool? isCorrect)
        {
            Caption = caption;
            IsCorrect = isCorrect;
        }

        public Answer() 
        { 
        }

        public override String ToString()
        {
            return $"Answer";
        }
    }

    public class Category : IDbEntry
    {
        public int ID { get; set;}
        public String? Caption { get; set;}
        [JsonIgnore]
        public bool IsValidEntry => !string.IsNullOrWhiteSpace(Caption);
        [JsonIgnore]
        public String StatusText => IsValidEntry ? $"Valid category: {Caption}" : "Invalid category";

        public Category(int id = 0, String name = "")
        {
            ID = id;
            Caption = name;
        }
        public Category()
        {
        }
        public override String ToString()
        {
            return $"Category";
        }

    }
    public class Question : IDbEntry
    {
        public int ID { get; set;}
        public String? Caption { get; set; }
        public Category? Category { get; set; } = new ();
        public List<Answer>? Answers { get; set; } = new ();
        public int Slot { get; set; }
        [JsonIgnore]
        public Boolean IsValidEntry => !string.IsNullOrWhiteSpace(Caption) && Category != null && Category.IsValidEntry && Answers != null &&
                       Answers.Count == 4 && Answers.All(a => a.IsValidEntry) && Answers.Any(a => a.IsCorrect == true);
        [JsonIgnore]
        public String StatusText => IsValidEntry ? $"Valid question: {Caption}" : "Invalid question";

        public Question(string? caption, Category? category, List<Answer>? answers)
        {
            Caption = caption;
            Category = category;
            Answers = answers;
        }

        public Question()
        {

        }

        public override String ToString() 
        {
            return $"Question";
        }
    }

}