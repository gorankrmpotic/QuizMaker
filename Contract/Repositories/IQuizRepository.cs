using Contract.DTOs;
using Model.Entities;

namespace Contract.Repositories
{
    public interface IQuizRepository
    {
        Task<PagedResultDto<QuizDto>> GetAllQuizzesAsync(PaginationFilter filter);
        Task<Quiz?> GetQuizByIdAsync(int id);
        Task InsertAsync(Quiz quiz);
        Task UpdateAsync(Quiz quiz);
        Task DeleteAsync(Quiz quiz);
    }
}
