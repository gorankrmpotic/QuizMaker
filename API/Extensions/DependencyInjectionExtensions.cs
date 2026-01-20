using Contract.Log;
using Contract.Repositories;
using Contract.Services;
using Repository;
using Repository.Repositories;
using Service;
using Logger;
using FluentValidation;
using Contract.DTOs;
using Service.Validators;

namespace API.Extensions
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IQuizService, QuizService>();
            services.AddScoped<IQuestionService, QuestionService>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IQuizRepository, QuizRepository>();
            services.AddScoped<IQuestionRepository, QuestionRepository>();

            services.AddSingleton<IQuizExportService, QuizExportService>();

            services.AddSingleton(typeof(IAppLogger<>), typeof(AppLogger<>));

            services.AddScoped<IValidator<CreateUpdateQuizDto>, CreateUpdateQuizDtoValidator>();


            return services;
        }
    }
}
