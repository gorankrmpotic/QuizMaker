
namespace Contract.DTOs
{
    public class CreateUpdateQuizDto
    {
        public required string Title { get; set; }
        public required List<QuestionDto> Questions { get; set; }
    }
}
