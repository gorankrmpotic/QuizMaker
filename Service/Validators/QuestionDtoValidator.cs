using Contract.DTOs;
using FluentValidation;

namespace Service.Validators
{
    public class QuestionDtoValidator : AbstractValidator<QuestionDto>  
    {
        public QuestionDtoValidator() 
        {
            When(q => q.Id == 0, () =>
            {
                RuleFor(q => q.Text)
                    .NotEmpty().WithMessage("Text is required for new questions");

                RuleFor(q => q.Answer)
                    .NotEmpty().WithMessage("Answer is required for new questions");
            });

            RuleFor(q => q.Text)
                .MaximumLength(1024).WithMessage("Text cannot exceed 1024 characters");

            RuleFor(q => q.Answer)
                .MaximumLength(1024).WithMessage("Answer cannot exceed 1024 characters");
        }
    }
}
