
using Contract.DTOs;
using Model.Entities;

namespace Contract.Services
{
    public interface IQuizService
    {
        Task<PagedResultDto<QuizDto>> GetAllQuizzesAsync(PaginationFilter filter);
        Task<Quiz?> GetQuizByIdAsync(int id);
        Task<Quiz> CreateQuizAsync(CreateUpdateQuizDto quiz);
        Task<Quiz?> UpdateQuizAsync(int id, CreateUpdateQuizDto quiz);
        Task<bool> DeleteQuizAsync(int id);

    }
}
