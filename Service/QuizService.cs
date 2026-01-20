using Contract.DTOs;
using Contract.Repositories;
using Contract.Services;
using FluentValidation;
using Model.Entities;

namespace Service
{
    public class QuizService : IQuizService
    {    
        private readonly IQuizRepository _quizRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateUpdateQuizDto> _quizValidator;

        public QuizService(IQuizRepository quizRepository, IUnitOfWork unitOfWork, IValidator<CreateUpdateQuizDto> quizValidator)
        {
            _quizRepository = quizRepository;
            _unitOfWork = unitOfWork;
            _quizValidator = quizValidator;
        }

        public async Task<PagedResultDto<QuizDto>> GetAllQuizzesAsync(PaginationFilter filter)
        { 
            return await _quizRepository.GetAllQuizzesAsync(filter);
        }

        public async Task<Quiz?> GetQuizByIdAsync(int id)
        { 
            return await _quizRepository.GetQuizByIdAsync(id);
        }

        public async Task<Quiz> CreateQuizAsync(CreateUpdateQuizDto quiz)
        {           
            var validationResult = _quizValidator.Validate(quiz);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            List<Question> questions = new List<Question>();

            foreach (var question in quiz.Questions)
            {
                if (question.Id > 0)
                {         
                    questions.Add(new Question { ID = question.Id });
                }
                else 
                {
                    questions.Add(new Question { Text = question.Text, Answer = question.Answer });
                }
            }

            var newQuiz = new Quiz 
            {
                Title = quiz.Title,
                Questions = questions
            };
            
            await _quizRepository.InsertAsync(newQuiz);
            await _unitOfWork.CommitAsync();

            return newQuiz;
        }

        public async Task<Quiz?> UpdateQuizAsync(int id, CreateUpdateQuizDto quiz)
        {
            var validationResult = _quizValidator.Validate(quiz);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var quizToUpdate = await _quizRepository.GetQuizByIdAsync(id);

            if (quizToUpdate == null)
            {
                return null;
            }

            foreach (var question in quiz.Questions)
            {
                if (question.Id == 0)
                {
                    quizToUpdate.Questions.Add(new Question { Text = question.Text, Answer = question.Answer });
                }
                else
                {
                    if (!quizToUpdate.Questions.Any(q => q.ID == question.Id))
                    {
                        quizToUpdate.Questions.Add(new Question { ID = question.Id });
                    }
                }
            }
            
            if (quiz.Questions.Count != quizToUpdate.Questions.Count)
            {
                foreach (var question in quizToUpdate.Questions.Where(q => q.ID > 0))
                {
                    if (!quiz.Questions.Any(q => q.Id == question.ID))
                    {
                        quizToUpdate.Questions.Remove(question);
                    }
                }
            }
            
            await _quizRepository.UpdateAsync(quizToUpdate);
            await _unitOfWork.CommitAsync();

            return quizToUpdate;
        }        

        public async Task<bool> DeleteQuizAsync(int id)
        {             
            var quizToDelete = await _quizRepository.GetQuizByIdAsync(id);
            
            if (quizToDelete == null)
            {
                return false;
            }

            await _quizRepository.DeleteAsync(quizToDelete!);
            await _unitOfWork.CommitAsync();

            return true;
        }
    }
}
