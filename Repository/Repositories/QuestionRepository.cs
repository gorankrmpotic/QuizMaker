using Contract.DTOs;
using Contract.Repositories;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using Repository.Context;

namespace Repository.Repositories
{
    public sealed class QuestionRepository : IQuestionRepository
    {
        private readonly QuizMakerContext _context;

        public QuestionRepository(QuizMakerContext context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<Question>> SearchQuestionsAsync(QuestionFilter filter)
        {
            var query = _context.Questions
                .AsQueryable()
                .TagWith("SearchQuestionsAsync")
                .AsNoTracking()
                .Where(q => string.IsNullOrWhiteSpace(filter.QuestionText) || q.Text.Contains(filter.QuestionText, StringComparison.OrdinalIgnoreCase));


            var result = new PagedResultDto<Question>();
            result.TotalCount = await query.CountAsync();
            result.PageSize = filter.PageSize;
            result.CurrentPage = filter.Page;
            result.PageCount = (int)Math.Ceiling((double)result.TotalCount / filter.PageSize);
            result.Items = await query.Skip((result.CurrentPage - 1) * result.PageSize).Take(result.PageSize).ToListAsync();

            return result;
        }
    }
}
