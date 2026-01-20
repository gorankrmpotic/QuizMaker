using Contract.DTOs;
using Model.Entities;

namespace Contract.Services
{
    public interface IQuestionService
    {
        Task<PagedResultDto<Question>> SearchQuestions(QuestionFilter filter);
    }
}
