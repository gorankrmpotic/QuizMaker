using Contract.DTOs;
using Contract.Repositories;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using Repository.Context;

namespace Repository.Repositories
{
    public sealed class QuizRepository : IQuizRepository
    {
        private readonly QuizMakerContext _context;

        public QuizRepository(QuizMakerContext context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<QuizDto>> GetAllQuizzesAsync(PaginationFilter filter)
        {
            var query = _context.Quizzes
                .AsQueryable()
                .TagWith("GetAllQuizzesAsync")
                .AsNoTracking()
                .Select(q => new QuizDto 
                {
                    ID = q.ID,
                    Title = q.Title
                });

            var result = new PagedResultDto<QuizDto>();
            result.CurrentPage = filter.Page;
            result.PageSize = filter.PageSize;
            result.TotalCount = await query.CountAsync();
            result.PageCount = (int) Math.Ceiling((double)result.TotalCount / filter.PageSize);
            result.Items = await query.Skip((result.CurrentPage - 1) * result.PageSize).Take(result.PageSize).ToListAsync();

            return result;
        }

        public async Task<Quiz?> GetQuizByIdAsync(int id)
        {
            return await _context.Quizzes
                .AsQueryable()
                .TagWith("GetQuizByIdAsync")
                .AsNoTracking()
                .Where(q => q.ID == id)
                .Include(q => q.Questions).FirstOrDefaultAsync();
                    
        }

        public async Task InsertAsync(Quiz quiz)
        {
            if (quiz.Questions.Any(q => q.ID > 0))
            {
                foreach (var existing in quiz.Questions.Where(q => q.ID > 0))
                {
                    _context.Attach(existing);
                }
            }

            await _context.Quizzes.AddAsync(quiz);            
        }

        public async Task UpdateAsync(Quiz quiz)
        {
            _context.Attach(quiz);
            _context.Quizzes.Update(quiz);

            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Quiz quiz)
        {
            _context.Quizzes.Remove(quiz);
            await Task.CompletedTask;
        }
    }
}
