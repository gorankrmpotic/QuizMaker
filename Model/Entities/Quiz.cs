
namespace Model.Entities
{
    public class Quiz
    {
        public int ID { get; set; }
        public required string Title { get; set; }
        public required ICollection<Question> Questions { get; set; } = new List<Question>();
    }
}
