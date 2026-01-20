using Microsoft.EntityFrameworkCore;
using Model.Entities;

namespace Repository.Context
{
    public class QuizMakerContext : DbContext
    {
        public QuizMakerContext(DbContextOptions<QuizMakerContext> options) : base(options)
        {
        }

        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<Question> Questions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {            
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(QuizMakerContext).Assembly);
        }
    }
}
