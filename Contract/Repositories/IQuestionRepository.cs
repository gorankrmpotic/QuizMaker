using Contract.DTOs;
using Model.Entities;

namespace Contract.Repositories
{
    public interface IQuestionRepository
    {
        Task<PagedResultDto<Question>> SearchQuestionsAsync(QuestionFilter filter);
    }
}
