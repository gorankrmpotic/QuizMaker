using Contract.DTOs;
using Contract.Repositories;
using Contract.Services;
using Model.Entities;

namespace Service
{
    public class QuestionService : IQuestionService
    {
        private readonly IQuestionRepository _questionRepository;

        public QuestionService(IQuestionRepository questionRepository)
        {
            _questionRepository = questionRepository;
        }

        public async Task<PagedResultDto<Question>> SearchQuestions(QuestionFilter filter)
        {
            return await _questionRepository.SearchQuestionsAsync(filter);
        }
    }
}
