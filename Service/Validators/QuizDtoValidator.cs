using Contract.DTOs;
using FluentValidation;

namespace Service.Validators
{
    public class CreateUpdateQuizDtoValidator : AbstractValidator<CreateUpdateQuizDto>
    {
        public CreateUpdateQuizDtoValidator()
        {
            RuleFor(q => q.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(500).WithMessage("Title must not exceed 500 characters.");

            RuleFor(q => q.Questions)
                .NotEmpty().WithMessage("Quiz must have at least one question")
                .ForEach(q => q.SetValidator(new QuestionDtoValidator()));
        }
    }
}
